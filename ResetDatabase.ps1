# Reset Database Script
# Chạy lệnh này trong Package Manager Console để xóa và tạo lại database từ đầu

Write-Host "========== Resetting Database ==========" -ForegroundColor Yellow

# Drop database (xóa toàn bộ)
Write-Host "Step 1: Dropping database..." -ForegroundColor Cyan
try {
    Update-Database -TargetMigration:0 -Force
    Write-Host "✓ Database dropped successfully" -ForegroundColor Green
} catch {
    Write-Host "! Database might not exist yet, continuing..." -ForegroundColor Yellow
}

# Recreate database và chạy migrations
Write-Host "`nStep 2: Creating database and running migrations..." -ForegroundColor Cyan
try {
    Update-Database -Verbose
    Write-Host "✓ Database created and seeded successfully!" -ForegroundColor Green
} catch {
    Write-Host "✗ Error occurred. Check the Output window for details." -ForegroundColor Red
    Write-Host "   View -> Output -> Show output from: Entity Framework" -ForegroundColor Yellow
    throw
}

Write-Host "`n========== Database Reset Complete! ==========" -ForegroundColor Green
