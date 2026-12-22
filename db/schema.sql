-- Lược đồ CSDL phòng khám tai mũi họng (PostgreSQL)
-- Chạy một lần trên CSDL trống, mã hóa UTF8.
SET client_encoding = 'UTF8';

BEGIN;

CREATE TABLE benh_nhan (
    id             bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ho_ten         text NOT NULL,
    nam_sinh       integer CHECK (nam_sinh BETWEEN 1900 AND 2100),
    gioi_tinh      text CHECK (gioi_tinh IN ('NAM', 'NU', 'KHAC')),
    so_dien_thoai  text,
    dia_chi        text,
    tao_luc        timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE lich_hen (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    benh_nhan_id  bigint NOT NULL REFERENCES benh_nhan(id),
    gio_hen       timestamptz NOT NULL
);

-- Mỗi ngày một dòng. Mọi lệnh làm đổi hàng đợi phải khóa dòng này trước
-- (SELECT ... FOR UPDATE), nhờ đó các lệnh chạy lần lượt.
CREATE TABLE buoi_kham (
    ngay           date PRIMARY KEY,
    so_cuoi        integer  NOT NULL DEFAULT 0,  -- số thứ tự đã cấp gần nhất
    vi_tri_vong    smallint NOT NULL DEFAULT 0   -- ô sẽ xét kế tiếp: 0=H 1=Q 2=H 3=V
                   CHECK (vi_tri_vong BETWEEN 0 AND 3)
);

-- Thứ tự vào hàng, tăng dần cho mọi phòng. Lấy số mới mỗi khi vào một hàng chờ.
CREATE SEQUENCE seq_vao_hang;

CREATE TABLE luot_kham (
    id               bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    benh_nhan_id     bigint  NOT NULL REFERENCES benh_nhan(id),
    lich_hen_id      bigint  UNIQUE REFERENCES lich_hen(id),
    ngay             date    NOT NULL REFERENCES buoi_kham(ngay),
    so_thu_tu        integer NOT NULL,
    loai_dang_ky     char(1) NOT NULL CHECK (loai_dang_ky IN ('H', 'V')),
    trang_thai       text    NOT NULL CHECK (trang_thai IN (
                         'CHO_P1', 'DANG_KHAM',
                         'CHO_P2', 'DANG_DO',
                         'CHO_P3', 'DANG_NOI_SOI',
                         'CHO_THUOC', 'MOI_LAY_THUOC',
                         'HOAN_TAT', 'DA_HUY')),
    hang_p1          char(1) CHECK (hang_p1 IN ('H', 'V', 'Q')),  -- hàng con ở phòng 1
    thu_tu_vao_hang  bigint  NOT NULL DEFAULT nextval('seq_vao_hang'),
    so_lan_vang      smallint NOT NULL DEFAULT 0,
    dang_ky_luc      timestamptz NOT NULL DEFAULT now(),

    UNIQUE (ngay, so_thu_tu),
    CHECK (trang_thai NOT IN ('CHO_P1', 'DANG_KHAM') OR hang_p1 IS NOT NULL)
);

-- Một bệnh nhân chỉ có một lượt khám đang mở trong ngày.
CREATE UNIQUE INDEX uq_luot_dang_mo ON luot_kham (benh_nhan_id, ngay)
    WHERE trang_thai NOT IN ('HOAN_TAT', 'DA_HUY');

-- Phòng 1, 2, 3 mỗi phòng chỉ có một bệnh nhân bên trong.
CREATE UNIQUE INDEX uq_mot_nguoi_mot_phong ON luot_kham (ngay, trang_thai)
    WHERE trang_thai IN ('DANG_KHAM', 'DANG_DO', 'DANG_NOI_SOI');

CREATE INDEX ix_hang_cho ON luot_kham (ngay, trang_thai, hang_p1, thu_tu_vao_hang);

-- TREO:    ghi trong toa, để lần khám sau làm (chưa gắn lượt thực hiện)
-- CAN_LAM: phải làm trong lượt luot_thuc_hien_id
-- DA_LAM:  đã có kết quả
-- Khi đăng ký: chỉ định TREO của bệnh nhân chuyển sang CAN_LAM của lượt mới.
-- Khi hủy lượt khám: chỉ định CAN_LAM của lượt đó trở về TREO.
CREATE TABLE chi_dinh (
    id                 bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    benh_nhan_id       bigint NOT NULL REFERENCES benh_nhan(id),
    luot_tao_id        bigint NOT NULL REFERENCES luot_kham(id),
    luot_thuc_hien_id  bigint REFERENCES luot_kham(id),
    loai               text NOT NULL CHECK (loai IN ('THINH_LUC', 'NOI_SOI')),
    trang_thai         text NOT NULL CHECK (trang_thai IN ('TREO', 'CAN_LAM', 'DA_LAM')),
    tao_luc            timestamptz NOT NULL DEFAULT now(),

    -- Mỗi loại chỉ làm một lần trong một lượt khám (D3).
    CONSTRAINT uq_chi_dinh_mot_lan UNIQUE (luot_thuc_hien_id, loai),
    CHECK ((trang_thai = 'TREO') = (luot_thuc_hien_id IS NULL))
);

CREATE UNIQUE INDEX uq_chi_dinh_treo ON chi_dinh (benh_nhan_id, loai)
    WHERE trang_thai = 'TREO';

-- Kết quả đo thính lực hoặc nội soi.
CREATE TABLE ket_qua (
    id             bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    chi_dinh_id    bigint NOT NULL UNIQUE REFERENCES chi_dinh(id),
    mo_ta          text NOT NULL,
    thuc_hien_luc  timestamptz NOT NULL DEFAULT now()
);

-- Ảnh nằm trên đĩa máy chủ, CSDL chỉ giữ đường dẫn và mã băm.
-- Ảnh được tải lên trước, lúc đó ket_qua_id còn trống. Lưu kết quả xong mới gắn vào.
CREATE TABLE tep_anh (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    luot_kham_id  bigint NOT NULL REFERENCES luot_kham(id),
    loai          text   NOT NULL CHECK (loai IN ('THINH_LUC', 'NOI_SOI')),
    ket_qua_id    bigint REFERENCES ket_qua(id),
    ten_goc       text   NOT NULL,
    duong_dan     text   NOT NULL UNIQUE,
    kich_thuoc    bigint NOT NULL CHECK (kich_thuoc > 0),
    sha256        text   NOT NULL CHECK (sha256 ~ '^[0-9a-f]{64}$')
);

-- Ghi chú của bác sĩ phòng 1, mỗi lần vào phòng một dòng.
CREATE TABLE phieu_kham (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    luot_kham_id  bigint NOT NULL REFERENCES luot_kham(id),
    trieu_chung   text,
    chan_doan     text,
    kham_luc      timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE toa_thuoc (
    id             bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    luot_kham_id   bigint NOT NULL UNIQUE REFERENCES luot_kham(id),
    chan_doan      text   NOT NULL,
    ngay_tai_kham  date,
    ke_luc         timestamptz NOT NULL DEFAULT now(),
    phat_luc       timestamptz
);

CREATE TABLE toa_thuoc_chi_tiet (
    id         bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    toa_id     bigint  NOT NULL REFERENCES toa_thuoc(id),
    ten_thuoc  text    NOT NULL,
    so_luong   integer NOT NULL CHECK (so_luong > 0),
    cach_dung  text    NOT NULL
);

-- Chống xử lý trùng (D5). Ghi trong cùng transaction với lệnh.
-- Gặp lại mã cũ thì trả nguyên ket_qua đã lưu, không chạy lại lệnh.
CREATE TABLE yeu_cau (
    ma_yeu_cau  uuid  PRIMARY KEY,   -- máy khách sinh, giữ nguyên khi bấm lại
    loai_lenh   text  NOT NULL,
    ket_qua     jsonb NOT NULL,
    xu_ly_luc   timestamptz NOT NULL DEFAULT now()
);

-- Nhật ký chuyển trạng thái, dùng để đối chiếu thứ tự gọi khi demo.
CREATE TABLE nhat_ky (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    luot_kham_id  bigint NOT NULL REFERENCES luot_kham(id),
    tu            text,
    den           text NOT NULL,
    hang_p1       char(1),
    luc           timestamptz NOT NULL DEFAULT now()
);

CREATE FUNCTION ghi_nhat_ky() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        INSERT INTO nhat_ky (luot_kham_id, tu, den, hang_p1)
        VALUES (NEW.id, NULL, NEW.trang_thai, NEW.hang_p1);
    ELSIF NEW.trang_thai <> OLD.trang_thai THEN
        INSERT INTO nhat_ky (luot_kham_id, tu, den, hang_p1)
        VALUES (NEW.id, OLD.trang_thai, NEW.trang_thai, NEW.hang_p1);
    END IF;
    RETURN NULL;
END $$;

CREATE TRIGGER tg_nhat_ky AFTER INSERT OR UPDATE ON luot_kham
    FOR EACH ROW EXECUTE FUNCTION ghi_nhat_ky();

COMMIT;
