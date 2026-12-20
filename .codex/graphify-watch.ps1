param([switch]$Watch)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$graphify = Join-Path $env:USERPROFILE '.local\bin\graphify.exe'
if (-not (Test-Path -LiteralPath $graphify -PathType Leaf)) {
    throw "Graphify was not found at $graphify"
}

if (-not $Watch) {
    Start-Process -FilePath (Join-Path $PSHOME 'powershell.exe') -WorkingDirectory $root -WindowStyle Hidden `
        -ArgumentList '-NoProfile', '-NonInteractive', '-File', ('"{0}"' -f $PSCommandPath), '-Watch'
    return
}

$output = Join-Path $root 'graphify-out'
[void][IO.Directory]::CreateDirectory($output)
try {
    $watchLock = [IO.File]::Open((Join-Path $output '.codex-watch.lock'), 'OpenOrCreate', 'ReadWrite', 'None')
} catch [IO.IOException] {
    if (($_.Exception.HResult -band 0xffff) -ne 32) { throw }
    return
}

$log = Join-Path $output 'codex-watch.log'
try {
    $env:GRAPHIFY_OUT = 'graphify-out'
    $env:PYTHONUNBUFFERED = '1'
    Set-Location -LiteralPath $root
    Set-Content -LiteralPath $log -Value "Starting Graphify for $root" -Encoding utf8

    $graph = Join-Path $output 'graph.json'
    $refresh = if (Test-Path -LiteralPath $graph -PathType Leaf) {
        @('update', $root)
    } else {
        @('extract', $root, '--code-only', '--out', $root)
    }

    $ErrorActionPreference = 'Continue'
    & $graphify @refresh 2>&1 | Out-File -LiteralPath $log -Append -Encoding utf8
    $refreshExitCode = $LASTEXITCODE
    $ErrorActionPreference = 'Stop'
    if ($refreshExitCode -ne 0) {
        Add-Content -LiteralPath $log -Value "Graphify refresh exited with code $refreshExitCode." -Encoding utf8
    }
    if (-not (Test-Path -LiteralPath $graph -PathType Leaf)) {
        throw "Graphify did not create $graph"
    }

    $ErrorActionPreference = 'Continue'
    & $graphify watch $root 2>&1 | Out-File -LiteralPath $log -Append -Encoding utf8
    exit $LASTEXITCODE
} catch {
    Add-Content -LiteralPath $log -Value $_.ToString() -Encoding utf8
    throw
} finally {
    $watchLock.Dispose()
}
