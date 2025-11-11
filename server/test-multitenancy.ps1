# Script para testar multi-tenancy com dados aleatorios diferentes

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  TESTE DE MULTI-TENANCY" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""

Write-Host "Fazendo requisicoes para os 3 tenants..." -ForegroundColor Yellow

# Buscar produtos de cada tenant
$centro = Invoke-RestMethod -Uri "http://localhost:5098/api/produtos" -Headers @{"X-Tenant-ID"="supermercado-centro"} -Method Get
$norte = Invoke-RestMethod -Uri "http://localhost:5098/api/produtos" -Headers @{"X-Tenant-ID"="mercado-norte"} -Method Get
$sul = Invoke-RestMethod -Uri "http://localhost:5098/api/produtos" -Headers @{"X-Tenant-ID"="loja-sul"} -Method Get

# Mostrar resultados
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  SUPERMERCADO-CENTRO" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
$centro | Select-Object -First 5 | Format-Table id, nome, @{L="preco";E={"R$ " + $_.preco.ToString("F2")}}, categoria -AutoSize

Write-Host ""
Write-Host "========================================" -ForegroundColor Yellow
Write-Host "  MERCADO-NORTE" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Yellow
$norte | Select-Object -First 5 | Format-Table id, nome, @{L="preco";E={"R$ " + $_.preco.ToString("F2")}}, categoria -AutoSize

Write-Host ""
Write-Host "========================================" -ForegroundColor Magenta
Write-Host "  LOJA-SUL" -ForegroundColor Magenta
Write-Host "========================================" -ForegroundColor Magenta
$sul | Select-Object -First 5 | Format-Table id, nome, @{L="preco";E={"R$ " + $_.preco.ToString("F2")}}, categoria -AutoSize

# Resumo
Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  RESUMO" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host "Supermercado-Centro: $($centro.Count) produtos" -ForegroundColor Cyan
Write-Host "Mercado-Norte: $($norte.Count) produtos" -ForegroundColor Yellow
Write-Host "Loja-Sul: $($sul.Count) produtos" -ForegroundColor Magenta

# Verificar se os dados sao diferentes
$centroNomes = ($centro | Select-Object -First 10).nome -join ","
$norteNomes = ($norte | Select-Object -First 10).nome -join ","
$sulNomes = ($sul | Select-Object -First 10).nome -join ","

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  VALIDACAO" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green

if ($centroNomes -eq $norteNomes -or $centroNomes -eq $sulNomes -or $norteNomes -eq $sulNomes) {
    Write-Host "ERRO: Os tenants possuem dados IDENTICOS!" -ForegroundColor Red
    Write-Host "Reinicie a API apos popular os dados!" -ForegroundColor Red
} else {
    Write-Host "SUCESSO: Cada tenant possui dados DIFERENTES!" -ForegroundColor Green
    Write-Host "O multi-tenancy esta funcionando corretamente!" -ForegroundColor Green
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
