-- ========================================
-- SCRIPT TO HASH EXISTING PASSWORDS
-- ========================================
-- CẢNH BÁO: Script này sẽ hash tất cả passwords hiện có
-- Password mặc định "123" sẽ được hash thành "202CB962AC59075B964B07152D234B70"
-- Sau khi chạy script, tất cả users sẽ phải login bằng password "123"
-- ========================================

-- Để tính MD5 hash trong SQL Server, cần dùng HASHBYTES
-- Hash của "123" với MD5 = 202CB962AC59075B964B07152D234B70

BEGIN TRANSACTION;

DECLARE @HashedPassword NVARCHAR(50) = '202CB962AC59075B964B07152D234B70';

-- Update all existing passwords to hashed version
-- GIẢI THÍCH: Tất cả user hiện tại đang dùng password "123" plaintext
-- Sau update, họ vẫn login bằng "123" nhưng hệ thống sẽ hash và so sánh

UPDATE NguoiDung
SET MatKhau = @HashedPassword
WHERE MatKhau = '123'
   OR LEN(MatKhau) < 16; -- Passwords chưa hash thường ngắn

-- Kiểm tra kết quả
SELECT 
    NguoiDungId,
    TenDangNhap,
    VaiTro,
    MatKhau,
    CASE 
        WHEN MatKhau = @HashedPassword THEN 'Đã hash'
        ELSE 'Chưa hash'
    END AS TrangThaiPassword
FROM NguoiDung
ORDER BY VaiTro, TenDangNhap;

-- ROLLBACK; -- Uncomment dòng này để test trước
COMMIT; -- Uncomment khi đã chắc chắn

-- ========================================
-- SAU KHI CHẠY SCRIPT:
-- ========================================
-- 1. Tất cả users login bằng password "123" như trước
-- 2. Passwords mới tạo sẽ tự động được hash
-- 3. Đổi password cũng sẽ hash tự động
-- ========================================
