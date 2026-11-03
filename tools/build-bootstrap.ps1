# Regenerate whenever Bootstrap classes are added to Razor views or JavaScript.
$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '../wwwroot/lib/bootstrap/css')
try {
    npx --yes purgecss@7.0.2 --css bootstrap.min.css --content '../../../../Views/**/*.cshtml' '../../../js/*.js' --safelist show active disabled was-validated is-valid is-invalid fade collapsing --output ../../../css
    if ($LASTEXITCODE -ne 0) { throw 'Bootstrap CSS generation failed.' }
}
finally { Pop-Location }
