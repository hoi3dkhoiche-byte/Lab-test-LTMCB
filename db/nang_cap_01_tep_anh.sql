-- Chỉ dành cho CSDL đã tạo từ schema.sql trước ngày 22/12/2026 (bảng tep_anh chưa có luot_kham_id).
-- CSDL tạo mới từ schema.sql thì không cần chạy file này. Chạy lại nhiều lần cũng không sao.
SET client_encoding = 'UTF8';

ALTER TABLE tep_anh
    ADD COLUMN IF NOT EXISTS luot_kham_id bigint NOT NULL REFERENCES luot_kham(id),
    ADD COLUMN IF NOT EXISTS loai text NOT NULL CHECK (loai IN ('THINH_LUC', 'NOI_SOI')),
    ALTER COLUMN ket_qua_id DROP NOT NULL;
