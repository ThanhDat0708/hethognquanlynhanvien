SET NAMES utf8mb4;

START TRANSACTION;

INSERT INTO phong_ban (code, name, is_active)
VALUES ('DEV-DEMO', 'Phòng ban mẫu', 1)
ON DUPLICATE KEY UPDATE id = id;

INSERT INTO chuc_vu (code, name, default_allowance, is_active)
VALUES ('DEV-DEMO', 'Chức vụ mẫu', 0.00, 1)
ON DUPLICATE KEY UPDATE id = id;

COMMIT;
