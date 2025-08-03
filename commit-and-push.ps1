# Script para fazer commit e push das mudanças
Write-Host "🚀 Iniciando processo de commit e push..." -ForegroundColor Green

# Verificar se estamos no diretório correto
if (-not (Test-Path ".git")) {
    Write-Host "❌ Erro: Não estamos em um repositório Git!" -ForegroundColor Red
    exit 1
}

# Tentar usar Git de diferentes formas
$gitCommands = @(
    "git",
    "C:\Program Files\Git\bin\git.exe",
    "C:\Program Files (x86)\Git\bin\git.exe"
)

$gitPath = $null
foreach ($cmd in $gitCommands) {
    try {
        $result = & $cmd --version 2>$null
        if ($LASTEXITCODE -eq 0) {
            $gitPath = $cmd
            Write-Host "✅ Git encontrado em: $gitPath" -ForegroundColor Green
            break
        }
    }
    catch {
        # Ignorar erro e tentar próximo
    }
}

if (-not $gitPath) {
    Write-Host "❌ Erro: Git não encontrado!" -ForegroundColor Red
    Write-Host "💡 Instruções manuais:" -ForegroundColor Yellow
    Write-Host "1. Abra o GitHub Desktop ou Visual Studio" -ForegroundColor White
    Write-Host "2. Adicione todos os arquivos modificados" -ForegroundColor White
    Write-Host "3. Faça commit com a mensagem: 'feat: Expand GoF Patterns with 8 new patterns'" -ForegroundColor White
    Write-Host "4. Push para o repositório" -ForegroundColor White
    exit 1
}

# Adicionar todos os arquivos
Write-Host "📁 Adicionando arquivos..." -ForegroundColor Yellow
& $gitPath add .

# Verificar status
Write-Host "📊 Status do repositório:" -ForegroundColor Yellow
& $gitPath status

# Fazer commit
Write-Host "💾 Fazendo commit..." -ForegroundColor Yellow
$commitMessage = "feat: Expand GoF Patterns with 8 new patterns

- Add Builder pattern (Temple of Solomon)
- Add Prototype pattern (Multiplication of Loaves)
- Add Bridge pattern (Spiritual Gifts)
- Add Composite pattern (Body of Christ)
- Add Decorator pattern (High Priest Garments)
- Add Observer pattern (Prophets and Disciples)
- Add Strategy pattern (Prayer Forms)
- Add Template Method pattern (Temple Rituals)

Total: 12 GoF patterns implemented with biblical themes"

& $gitPath commit -m $commitMessage

# Fazer push
Write-Host "🚀 Fazendo push para o GitHub..." -ForegroundColor Yellow
& $gitPath push

Write-Host "✅ Processo concluído com sucesso!" -ForegroundColor Green 