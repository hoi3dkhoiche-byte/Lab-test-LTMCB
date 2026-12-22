-- Các truy vấn chạy trước mặt giảng viên. Chạy cả file, hoặc chép từng câu.
SET client_encoding = 'UTF8';

-- D1: thứ tự đã gọi vào phòng 1 hôm nay
SELECT row_number() OVER (ORDER BY n.id) AS luot_goi, l.so_thu_tu, n.hang_p1 AS hang, n.luc
FROM nhat_ky n JOIN luot_kham l ON l.id = n.luot_kham_id
WHERE n.den = 'DANG_KHAM' AND l.ngay = current_date
ORDER BY n.id;

-- D5: đếm trước và sau khi bấm "Đăng ký 10 bệnh nhân" trên hai quầy, phải tăng đúng 20
SELECT (SELECT count(*) FROM benh_nhan) AS so_benh_nhan,
       (SELECT count(*) FROM luot_kham WHERE ngay = current_date) AS so_luot_hom_nay;

-- D5: số thứ tự bị trùng, phải không có dòng nào
SELECT ngay, so_thu_tu, count(*) FROM luot_kham GROUP BY ngay, so_thu_tu HAVING count(*) > 1;

-- D6: mã băm của ảnh, đối chiếu với lệnh Get-FileHash trên máy gốc và máy chủ
SELECT t.id, b.ho_ten, t.ten_goc, t.kich_thuoc, t.sha256, t.duong_dan
FROM tep_anh t JOIN luot_kham l ON l.id = t.luot_kham_id JOIN benh_nhan b ON b.id = l.benh_nhan_id
ORDER BY t.id;

-- D7: mỗi trạng thái có bao nhiêu người và đi tiếp tới đâu
SELECT l.trang_thai, count(*) AS so_nguoi, d.di_tiep
FROM luot_kham l
LEFT JOIN (VALUES
    ('CHO_P1', 'gọi vào phòng 1'),
    ('DANG_KHAM', 'phòng 2, phòng 3 hoặc quầy thuốc'),
    ('CHO_P2', 'gọi vào phòng 2'),
    ('DANG_DO', 'phòng 3 hoặc quay lại phòng 1'),
    ('CHO_P3', 'gọi vào phòng 3'),
    ('DANG_NOI_SOI', 'phòng 2 hoặc quay lại phòng 1'),
    ('CHO_THUOC', 'mời lấy thuốc'),
    ('MOI_LAY_THUOC', 'phát thuốc'),
    ('HOAN_TAT', 'đã rời hệ thống'),
    ('DA_HUY', 'đã rời hệ thống')) AS d(trang_thai, di_tiep) USING (trang_thai)
WHERE l.ngay = current_date
GROUP BY l.trang_thai, d.di_tiep
ORDER BY l.trang_thai;

-- D7: tổng số người ở mọi trạng thái phải bằng số thứ tự lớn nhất đã cấp
SELECT count(*) AS so_luot_kham, b.so_cuoi AS so_da_cap, count(*) = b.so_cuoi AS khop
FROM luot_kham l JOIN buoi_kham b ON b.ngay = l.ngay
WHERE l.ngay = current_date
GROUP BY b.so_cuoi;

-- D7: người đang chờ làm mà không có chỉ định, hoặc chờ thuốc mà không có toa, phải không có dòng nào
SELECT l.so_thu_tu, l.trang_thai FROM luot_kham l
WHERE (l.trang_thai IN ('CHO_P2', 'DANG_DO') AND NOT EXISTS (
           SELECT 1 FROM chi_dinh c WHERE c.luot_thuc_hien_id = l.id AND c.loai = 'THINH_LUC' AND c.trang_thai = 'CAN_LAM'))
   OR (l.trang_thai IN ('CHO_P3', 'DANG_NOI_SOI') AND NOT EXISTS (
           SELECT 1 FROM chi_dinh c WHERE c.luot_thuc_hien_id = l.id AND c.loai = 'NOI_SOI' AND c.trang_thai = 'CAN_LAM'))
   OR (l.trang_thai IN ('CHO_THUOC', 'MOI_LAY_THUOC', 'HOAN_TAT') AND NOT EXISTS (
           SELECT 1 FROM toa_thuoc t WHERE t.luot_kham_id = l.id));
