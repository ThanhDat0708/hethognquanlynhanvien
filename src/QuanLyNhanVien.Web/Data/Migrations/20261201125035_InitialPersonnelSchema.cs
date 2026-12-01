using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyNhanVien.Web.Data.Migrations;

/// <inheritdoc />
public partial class _20261201125035_InitialPersonnelSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("ALTER DATABASE DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "bieu_mau_cong_ty",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                version = table.Column<int>(type: "int", nullable: false),
                name = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                keywords = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                description = table.Column<string>(type: "longtext", nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                file_storage_key = table.Column<string>(type: "varchar(400)", maxLength: 400, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                original_file_name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                is_active = table.Column<bool>(type: "tinyint(1)", nullable: false),
                effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                effective_to = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_bieu_mau_cong_ty", x => x.id);
                table.CheckConstraint("ck_bieu_mau_cong_ty_dates", "effective_to IS NULL OR effective_to >= effective_from");
                table.CheckConstraint("ck_bieu_mau_cong_ty_version", "version > 0");
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "chuc_vu",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                code = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                default_allowance = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                is_active = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_chuc_vu", x => x.id);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "tai_khoan",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                username = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                email = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                password_hash = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                role = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false, collation: "utf8mb4_bin")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                is_active = table.Column<bool>(type: "tinyint(1)", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tai_khoan", x => x.id);
                table.CheckConstraint("ck_tai_khoan_role", "BINARY role IN ('ADMIN', 'EMPLOYEE', 'APPLICANT')");
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "tai_lieu_tri_thuc",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                version = table.Column<int>(type: "int", nullable: false),
                category = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                title = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                content = table.Column<string>(type: "longtext", nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                extracted_text = table.Column<string>(type: "longtext", nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                file_storage_key = table.Column<string>(type: "varchar(400)", maxLength: 400, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                processing_status = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                is_active = table.Column<bool>(type: "tinyint(1)", nullable: false),
                effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                effective_to = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tai_lieu_tri_thuc", x => x.id);
                table.CheckConstraint("ck_tai_lieu_tri_thuc_dates", "effective_to IS NULL OR effective_to >= effective_from");
                table.CheckConstraint("ck_tai_lieu_tri_thuc_version", "version > 0");
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "lich_su_hoi_thoai_ai",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                account_id = table.Column<long>(type: "bigint", nullable: false),
                session_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                message_role = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                content = table.Column<string>(type: "longtext", nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_lich_su_hoi_thoai_ai", x => x.id);
                table.ForeignKey(
                    name: "FK_lich_su_hoi_thoai_ai_tai_khoan_account_id",
                    column: x => x.account_id,
                    principalTable: "tai_khoan",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "nhat_ky_hoat_dong",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                actor_account_id = table.Column<long>(type: "bigint", nullable: true),
                action = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                target_type = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                target_id = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                source = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                outcome = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                changed_fields = table.Column<string>(type: "longtext", nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                occurred_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_nhat_ky_hoat_dong", x => x.id);
                table.ForeignKey(
                    name: "FK_nhat_ky_hoat_dong_tai_khoan_actor_account_id",
                    column: x => x.actor_account_id,
                    principalTable: "tai_khoan",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "thong_bao",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                created_by_account_id = table.Column<long>(type: "bigint", nullable: true),
                event_key = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                title = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                body = table.Column<string>(type: "longtext", nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_thong_bao", x => x.id);
                table.ForeignKey(
                    name: "FK_thong_bao_tai_khoan_created_by_account_id",
                    column: x => x.created_by_account_id,
                    principalTable: "tai_khoan",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "ung_vien",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                account_id = table.Column<long>(type: "bigint", nullable: false),
                full_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                phone = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                date_of_birth = table.Column<DateOnly>(type: "date", nullable: true),
                address = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                cv_storage_key = table.Column<string>(type: "varchar(400)", maxLength: 400, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ung_vien", x => x.id);
                table.ForeignKey(
                    name: "FK_ung_vien_tai_khoan_account_id",
                    column: x => x.account_id,
                    principalTable: "tai_khoan",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "nguoi_nhan_thong_bao",
            columns: table => new
            {
                notification_id = table.Column<long>(type: "bigint", nullable: false),
                recipient_account_id = table.Column<long>(type: "bigint", nullable: false),
                read_at = table.Column<DateTime>(type: "datetime(6)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_nguoi_nhan_thong_bao", x => new { x.notification_id, x.recipient_account_id });
                table.ForeignKey(
                    name: "FK_nguoi_nhan_thong_bao_tai_khoan_recipient_account_id",
                    column: x => x.recipient_account_id,
                    principalTable: "tai_khoan",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_nguoi_nhan_thong_bao_thong_bao_notification_id",
                    column: x => x.notification_id,
                    principalTable: "thong_bao",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "bang_luong",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                employee_id = table.Column<long>(type: "bigint", nullable: false),
                period = table.Column<DateOnly>(type: "date", nullable: false),
                status = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                base_salary = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                allowance = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                paid_leave_days = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false),
                work_days = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false),
                overtime_pay = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                reward_amount = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                insurance_amount = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                tax_amount = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                deduction_amount = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                net_pay = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                finalized_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                paid_at = table.Column<DateTime>(type: "datetime(6)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_bang_luong", x => x.id);
                table.CheckConstraint("ck_bang_luong_period", "DAYOFMONTH(period) = 1");
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "cham_cong",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                employee_id = table.Column<long>(type: "bigint", nullable: false),
                work_date = table.Column<DateOnly>(type: "date", nullable: false),
                check_in_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                check_out_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                adjustment_reason = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                overtime_minutes = table.Column<int>(type: "int", nullable: false),
                overtime_status = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                overtime_reviewed_by_account_id = table.Column<long>(type: "bigint", nullable: true),
                overtime_reviewed_at = table.Column<DateTime>(type: "datetime(6)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_cham_cong", x => x.id);
                table.CheckConstraint("ck_cham_cong_overtime", "overtime_minutes >= 0");
                table.CheckConstraint("ck_cham_cong_times", "check_out_at IS NULL OR (check_in_at IS NOT NULL AND check_out_at >= check_in_at)");
                table.ForeignKey(
                    name: "FK_cham_cong_tai_khoan_overtime_reviewed_by_account_id",
                    column: x => x.overtime_reviewed_by_account_id,
                    principalTable: "tai_khoan",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "don_nghi_phep",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                employee_id = table.Column<long>(type: "bigint", nullable: false),
                leave_type = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                from_date = table.Column<DateOnly>(type: "date", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: false),
                reason = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                status = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                reviewed_by_account_id = table.Column<long>(type: "bigint", nullable: true),
                reviewed_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                review_note = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_don_nghi_phep", x => x.id);
                table.CheckConstraint("ck_don_nghi_phep_dates", "to_date >= from_date");
                table.ForeignKey(
                    name: "FK_don_nghi_phep_tai_khoan_reviewed_by_account_id",
                    column: x => x.reviewed_by_account_id,
                    principalTable: "tai_khoan",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "ho_so_ung_tuyen",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                applicant_id = table.Column<long>(type: "bigint", nullable: false),
                job_posting_id = table.Column<long>(type: "bigint", nullable: false),
                status = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                is_active = table.Column<bool>(type: "tinyint(1)", nullable: false),
                cover_letter = table.Column<string>(type: "longtext", nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                expected_salary = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: true),
                cv_storage_key = table.Column<string>(type: "varchar(400)", maxLength: 400, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                applied_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                accepted_employee_id = table.Column<long>(type: "bigint", nullable: true),
                active_slot = table.Column<int>(type: "int", nullable: true, computedColumnSql: "CASE WHEN is_active <> 0 THEN 1 ELSE NULL END", stored: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ho_so_ung_tuyen", x => x.id);
                table.ForeignKey(
                    name: "FK_ho_so_ung_tuyen_ung_vien_applicant_id",
                    column: x => x.applicant_id,
                    principalTable: "ung_vien",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "lich_phong_van",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                job_application_id = table.Column<long>(type: "bigint", nullable: false),
                interviewer_account_id = table.Column<long>(type: "bigint", nullable: false),
                starts_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                ends_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                location = table.Column<string>(type: "varchar(400)", maxLength: 400, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                status = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                notes = table.Column<string>(type: "longtext", nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                result = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_lich_phong_van", x => x.id);
                table.CheckConstraint("ck_lich_phong_van_times", "ends_at > starts_at");
                table.ForeignKey(
                    name: "FK_lich_phong_van_ho_so_ung_tuyen_job_application_id",
                    column: x => x.job_application_id,
                    principalTable: "ho_so_ung_tuyen",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_lich_phong_van_tai_khoan_interviewer_account_id",
                    column: x => x.interviewer_account_id,
                    principalTable: "tai_khoan",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "hop_dong",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                employee_id = table.Column<long>(type: "bigint", nullable: false),
                code = table.Column<string>(type: "varchar(48)", maxLength: 48, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                contract_type = table.Column<string>(type: "varchar(48)", maxLength: 48, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                start_date = table.Column<DateOnly>(type: "date", nullable: false),
                end_date = table.Column<DateOnly>(type: "date", nullable: true),
                terminated_on = table.Column<DateOnly>(type: "date", nullable: true),
                base_salary = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                allowance = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                file_storage_key = table.Column<string>(type: "varchar(400)", maxLength: 400, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_hop_dong", x => x.id);
                table.CheckConstraint("ck_hop_dong_dates", "(end_date IS NULL OR end_date >= start_date) AND (terminated_on IS NULL OR terminated_on >= start_date)");
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "nhan_vien",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                account_id = table.Column<long>(type: "bigint", nullable: false),
                department_id = table.Column<long>(type: "bigint", nullable: false),
                position_id = table.Column<long>(type: "bigint", nullable: false),
                code = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                full_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                date_of_birth = table.Column<DateOnly>(type: "date", nullable: true),
                phone = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                address = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                identity_number = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                photo_storage_key = table.Column<string>(type: "varchar(400)", maxLength: 400, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                bank_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                bank_account_number = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                insurance_number = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                tax_code = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                hired_on = table.Column<DateOnly>(type: "date", nullable: false),
                terminated_on = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_nhan_vien", x => x.id);
                table.ForeignKey(
                    name: "FK_nhan_vien_chuc_vu_position_id",
                    column: x => x.position_id,
                    principalTable: "chuc_vu",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_nhan_vien_tai_khoan_account_id",
                    column: x => x.account_id,
                    principalTable: "tai_khoan",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "phong_ban",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                code = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                manager_employee_id = table.Column<long>(type: "bigint", nullable: true),
                is_active = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_phong_ban", x => x.id);
                table.ForeignKey(
                    name: "FK_phong_ban_nhan_vien_manager_employee_id",
                    column: x => x.manager_employee_id,
                    principalTable: "nhan_vien",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "thuong_ky_luat",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                employee_id = table.Column<long>(type: "bigint", nullable: false),
                kind = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                reason = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                period = table.Column<DateOnly>(type: "date", nullable: false),
                reward_amount = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: true),
                deduction_amount = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: true),
                status = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                reviewed_by_account_id = table.Column<long>(type: "bigint", nullable: true),
                reviewed_at = table.Column<DateTime>(type: "datetime(6)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_thuong_ky_luat", x => x.id);
                table.CheckConstraint("ck_thuong_ky_luat_period", "DAYOFMONTH(period) = 1");
                table.ForeignKey(
                    name: "FK_thuong_ky_luat_nhan_vien_employee_id",
                    column: x => x.employee_id,
                    principalTable: "nhan_vien",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_thuong_ky_luat_tai_khoan_reviewed_by_account_id",
                    column: x => x.reviewed_by_account_id,
                    principalTable: "tai_khoan",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateTable(
            name: "tin_tuyen_dung",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                department_id = table.Column<long>(type: "bigint", nullable: false),
                position_id = table.Column<long>(type: "bigint", nullable: false),
                title = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                description = table.Column<string>(type: "longtext", nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                status = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                application_deadline = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                published_at = table.Column<DateTime>(type: "datetime(6)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tin_tuyen_dung", x => x.id);
                table.ForeignKey(
                    name: "FK_tin_tuyen_dung_chuc_vu_position_id",
                    column: x => x.position_id,
                    principalTable: "chuc_vu",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_tin_tuyen_dung_phong_ban_department_id",
                    column: x => x.department_id,
                    principalTable: "phong_ban",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4")
            .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

        migrationBuilder.CreateIndex(
            name: "ix_bang_luong_period_status",
            table: "bang_luong",
            columns: new[] { "period", "status" });

        migrationBuilder.CreateIndex(
            name: "ux_bang_luong_employee_id_period",
            table: "bang_luong",
            columns: new[] { "employee_id", "period" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_bieu_mau_cong_ty_is_active_name",
            table: "bieu_mau_cong_ty",
            columns: new[] { "is_active", "name" });

        migrationBuilder.CreateIndex(
            name: "ux_bieu_mau_cong_ty_code_version",
            table: "bieu_mau_cong_ty",
            columns: new[] { "code", "version" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_cham_cong_overtime_reviewed_by_account_id",
            table: "cham_cong",
            column: "overtime_reviewed_by_account_id");

        migrationBuilder.CreateIndex(
            name: "ix_cham_cong_work_date",
            table: "cham_cong",
            column: "work_date");

        migrationBuilder.CreateIndex(
            name: "ux_cham_cong_employee_id_work_date",
            table: "cham_cong",
            columns: new[] { "employee_id", "work_date" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ux_chuc_vu_code",
            table: "chuc_vu",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_don_nghi_phep_employee_id_from_date_to_date",
            table: "don_nghi_phep",
            columns: new[] { "employee_id", "from_date", "to_date" });

        migrationBuilder.CreateIndex(
            name: "IX_don_nghi_phep_reviewed_by_account_id",
            table: "don_nghi_phep",
            column: "reviewed_by_account_id");

        migrationBuilder.CreateIndex(
            name: "ix_don_nghi_phep_status_from_date",
            table: "don_nghi_phep",
            columns: new[] { "status", "from_date" });

        migrationBuilder.CreateIndex(
            name: "ix_ho_so_ung_tuyen_job_posting_id_status",
            table: "ho_so_ung_tuyen",
            columns: new[] { "job_posting_id", "status" });

        migrationBuilder.CreateIndex(
            name: "ux_ho_so_ung_tuyen_accepted_employee_id",
            table: "ho_so_ung_tuyen",
            column: "accepted_employee_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ux_ho_so_ung_tuyen_active",
            table: "ho_so_ung_tuyen",
            columns: new[] { "applicant_id", "job_posting_id", "active_slot" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_hop_dong_employee_id_start_date",
            table: "hop_dong",
            columns: new[] { "employee_id", "start_date" });

        migrationBuilder.CreateIndex(
            name: "ux_hop_dong_code",
            table: "hop_dong",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_lich_phong_van_interviewer_account_id_starts_at_ends_at",
            table: "lich_phong_van",
            columns: new[] { "interviewer_account_id", "starts_at", "ends_at" });

        migrationBuilder.CreateIndex(
            name: "ix_lich_phong_van_job_application_id_starts_at",
            table: "lich_phong_van",
            columns: new[] { "job_application_id", "starts_at" });

        migrationBuilder.CreateIndex(
            name: "ix_lich_su_hoi_thoai_ai_account_id_created_at",
            table: "lich_su_hoi_thoai_ai",
            columns: new[] { "account_id", "created_at" });

        migrationBuilder.CreateIndex(
            name: "ix_lich_su_hoi_thoai_ai_account_id_session_id_created_at",
            table: "lich_su_hoi_thoai_ai",
            columns: new[] { "account_id", "session_id", "created_at" });

        migrationBuilder.CreateIndex(
            name: "ix_nguoi_nhan_thong_bao_recipient_account_id_read_at",
            table: "nguoi_nhan_thong_bao",
            columns: new[] { "recipient_account_id", "read_at" });

        migrationBuilder.CreateIndex(
            name: "IX_nhan_vien_department_id",
            table: "nhan_vien",
            column: "department_id");

        migrationBuilder.CreateIndex(
            name: "IX_nhan_vien_position_id",
            table: "nhan_vien",
            column: "position_id");

        migrationBuilder.CreateIndex(
            name: "ux_nhan_vien_account_id",
            table: "nhan_vien",
            column: "account_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ux_nhan_vien_code",
            table: "nhan_vien",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_nhat_ky_hoat_dong_actor_account_id_occurred_at",
            table: "nhat_ky_hoat_dong",
            columns: new[] { "actor_account_id", "occurred_at" });

        migrationBuilder.CreateIndex(
            name: "ix_nhat_ky_hoat_dong_target_type_target_id_occurred_at",
            table: "nhat_ky_hoat_dong",
            columns: new[] { "target_type", "target_id", "occurred_at" });

        migrationBuilder.CreateIndex(
            name: "IX_phong_ban_manager_employee_id",
            table: "phong_ban",
            column: "manager_employee_id");

        migrationBuilder.CreateIndex(
            name: "ux_phong_ban_code",
            table: "phong_ban",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ux_tai_khoan_email",
            table: "tai_khoan",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ux_tai_khoan_username",
            table: "tai_khoan",
            column: "username",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_tai_lieu_tri_thuc_is_active_effective_from_effective_to",
            table: "tai_lieu_tri_thuc",
            columns: new[] { "is_active", "effective_from", "effective_to" });

        migrationBuilder.CreateIndex(
            name: "ux_tai_lieu_tri_thuc_code_version",
            table: "tai_lieu_tri_thuc",
            columns: new[] { "code", "version" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_thong_bao_created_at",
            table: "thong_bao",
            column: "created_at");

        migrationBuilder.CreateIndex(
            name: "IX_thong_bao_created_by_account_id",
            table: "thong_bao",
            column: "created_by_account_id");

        migrationBuilder.CreateIndex(
            name: "ux_thong_bao_event_key",
            table: "thong_bao",
            column: "event_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_thuong_ky_luat_employee_id_period",
            table: "thuong_ky_luat",
            columns: new[] { "employee_id", "period" });

        migrationBuilder.CreateIndex(
            name: "IX_thuong_ky_luat_reviewed_by_account_id",
            table: "thuong_ky_luat",
            column: "reviewed_by_account_id");

        migrationBuilder.CreateIndex(
            name: "IX_tin_tuyen_dung_department_id",
            table: "tin_tuyen_dung",
            column: "department_id");

        migrationBuilder.CreateIndex(
            name: "IX_tin_tuyen_dung_position_id",
            table: "tin_tuyen_dung",
            column: "position_id");

        migrationBuilder.CreateIndex(
            name: "ix_tin_tuyen_dung_status_application_deadline",
            table: "tin_tuyen_dung",
            columns: new[] { "status", "application_deadline" });

        migrationBuilder.CreateIndex(
            name: "ux_ung_vien_account_id",
            table: "ung_vien",
            column: "account_id",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_bang_luong_nhan_vien_employee_id",
            table: "bang_luong",
            column: "employee_id",
            principalTable: "nhan_vien",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_cham_cong_nhan_vien_employee_id",
            table: "cham_cong",
            column: "employee_id",
            principalTable: "nhan_vien",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_don_nghi_phep_nhan_vien_employee_id",
            table: "don_nghi_phep",
            column: "employee_id",
            principalTable: "nhan_vien",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ho_so_ung_tuyen_nhan_vien_accepted_employee_id",
            table: "ho_so_ung_tuyen",
            column: "accepted_employee_id",
            principalTable: "nhan_vien",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ho_so_ung_tuyen_tin_tuyen_dung_job_posting_id",
            table: "ho_so_ung_tuyen",
            column: "job_posting_id",
            principalTable: "tin_tuyen_dung",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_hop_dong_nhan_vien_employee_id",
            table: "hop_dong",
            column: "employee_id",
            principalTable: "nhan_vien",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_nhan_vien_phong_ban_department_id",
            table: "nhan_vien",
            column: "department_id",
            principalTable: "phong_ban",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_phong_ban_nhan_vien_manager_employee_id",
            table: "phong_ban");

        migrationBuilder.DropTable(
            name: "bang_luong");

        migrationBuilder.DropTable(
            name: "bieu_mau_cong_ty");

        migrationBuilder.DropTable(
            name: "cham_cong");

        migrationBuilder.DropTable(
            name: "don_nghi_phep");

        migrationBuilder.DropTable(
            name: "hop_dong");

        migrationBuilder.DropTable(
            name: "lich_phong_van");

        migrationBuilder.DropTable(
            name: "lich_su_hoi_thoai_ai");

        migrationBuilder.DropTable(
            name: "nguoi_nhan_thong_bao");

        migrationBuilder.DropTable(
            name: "nhat_ky_hoat_dong");

        migrationBuilder.DropTable(
            name: "tai_lieu_tri_thuc");

        migrationBuilder.DropTable(
            name: "thuong_ky_luat");

        migrationBuilder.DropTable(
            name: "ho_so_ung_tuyen");

        migrationBuilder.DropTable(
            name: "thong_bao");

        migrationBuilder.DropTable(
            name: "tin_tuyen_dung");

        migrationBuilder.DropTable(
            name: "ung_vien");

        migrationBuilder.DropTable(
            name: "nhan_vien");

        migrationBuilder.DropTable(
            name: "chuc_vu");

        migrationBuilder.DropTable(
            name: "phong_ban");

        migrationBuilder.DropTable(
            name: "tai_khoan");
    }
}
