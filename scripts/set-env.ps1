# Salin file ini menjadi scripts/set-env.local.ps1 (sudah di-.gitignore), isi nilainya,
# lalu jalankan di terminal VS Code:  . .\scripts\set-env.local.ps1
# Variabel hanya berlaku untuk sesi terminal tersebut. Isi CUKUP penyedia yang Anda pakai.

# ---------- Foundry Local (gratis, offline) ----------
# Port dinamis. Cek dengan: foundry service status
$status = (foundry service status) 2>$null | Out-String
if ($status -match 'http://(127\.0\.0\.1|localhost):(\d+)') {
    $env:LOCAL_ENDPOINT = "http://localhost:$($Matches[2])/v1"
} else {
    $env:LOCAL_ENDPOINT = "http://localhost:5273/v1"   # isi manual jika deteksi gagal
}
$env:LOCAL_MODEL = "phi-4-mini"

# ---------- Google Gemini API (gratis, kunci dari https://aistudio.google.com/apikey) ----------
$env:GEMINI_API_KEY = ""
# $env:GEMINI_MODEL = "gemini-flash-latest"   # opsional; lihat daftar: dotnet run --project src/01-HelloFoundry -- --provider gemini --models

# ---------- GitHub Models (gratis, PAT fine-grained dengan izin Models: read) ----------
# Buat di https://github.com/settings/personal-access-tokens
$env:GITHUB_TOKEN = ""
# $env:GITHUB_MODEL = "openai/gpt-4.1-mini"

# ---------- Groq (gratis, kunci dari https://console.groq.com/keys) ----------
$env:GROQ_API_KEY = ""
# $env:GROQ_MODEL = "openai/gpt-oss-20b"

# ---------- Microsoft Foundry (cloud, butuh langganan Azure) ----------
# Portal: https://ai.azure.com  > proyek > Models + endpoints > deployment
$env:FOUNDRY_ENDPOINT   = "https://NAMA-RESOURCE.openai.azure.com/openai/v1/"
$env:FOUNDRY_API_KEY    = ""
$env:FOUNDRY_DEPLOYMENT = "gpt-4.1-mini"   # NAMA DEPLOYMENT, bukan nama model

# ---------- Penyedia lain kompatibel OpenAI (OpenRouter, Ollama, LM Studio) ----------
# $env:COMPAT_ENDPOINT = "https://openrouter.ai/api/v1"
# $env:COMPAT_API_KEY  = ""
# $env:COMPAT_MODEL    = ""

Write-Host "LOCAL_ENDPOINT = $env:LOCAL_ENDPOINT"
foreach ($n in "GEMINI_API_KEY","GITHUB_TOKEN","GROQ_API_KEY","FOUNDRY_API_KEY") {
    $v = [Environment]::GetEnvironmentVariable($n)
    Write-Host ("{0,-16} = {1}" -f $n, $(if ($v) { "terisi" } else { "(kosong)" }))
}
