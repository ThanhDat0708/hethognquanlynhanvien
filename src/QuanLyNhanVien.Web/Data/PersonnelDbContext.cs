using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Web.Data.Entities;

namespace QuanLyNhanVien.Web.Data;

public sealed class PersonnelDbContext(DbContextOptions<PersonnelDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmploymentContract> EmploymentContracts => Set<EmploymentContract>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<Attendance> AttendanceRecords => Set<Attendance>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<RewardDiscipline> RewardsAndDiscipline => Set<RewardDiscipline>();
    public DbSet<Payroll> PayrollRecords => Set<Payroll>();
    public DbSet<JobPosting> JobPostings => Set<JobPosting>();
    public DbSet<Applicant> Applicants => Set<Applicant>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<Interview> Interviews => Set<Interview>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationRecipient> NotificationRecipients => Set<NotificationRecipient>();
    public DbSet<KnowledgeDocument> KnowledgeDocuments => Set<KnowledgeDocument>();
    public DbSet<CompanyForm> CompanyForms => Set<CompanyForm>();
    public DbSet<AiChatMessage> AiChatMessages => Set<AiChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasCharSet("utf8mb4").UseCollation("utf8mb4_unicode_ci");

        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable("tai_khoan", table =>
            {
                table.HasCheckConstraint("ck_tai_khoan_role", "BINARY role IN ('ADMIN', 'EMPLOYEE', 'APPLICANT')");
            });
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Username).HasColumnName("username").HasMaxLength(100);
            entity.Property(x => x.Email).HasColumnName("email").HasMaxLength(254);
            entity.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(512);
            entity.Property(x => x.Role).HasColumnName("role").HasMaxLength(16).UseCollation("utf8mb4_bin");
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime(6)");
            entity.HasIndex(x => x.Username).HasDatabaseName("ux_tai_khoan_username").IsUnique();
            entity.HasIndex(x => x.Email).HasDatabaseName("ux_tai_khoan_email").IsUnique();
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("phong_ban");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(32);
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(150);
            entity.Property(x => x.ManagerEmployeeId).HasColumnName("manager_employee_id");
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.HasIndex(x => x.Code).HasDatabaseName("ux_phong_ban_code").IsUnique();
            entity.HasOne<Employee>().WithMany().HasForeignKey(x => x.ManagerEmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.ToTable("chuc_vu");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(32);
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(150);
            entity.Property(x => x.DefaultAllowance).HasColumnName("default_allowance").HasPrecision(19, 2);
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.HasIndex(x => x.Code).HasDatabaseName("ux_chuc_vu_code").IsUnique();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("nhan_vien");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.AccountId).HasColumnName("account_id");
            entity.Property(x => x.DepartmentId).HasColumnName("department_id");
            entity.Property(x => x.PositionId).HasColumnName("position_id");
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(32);
            entity.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150);
            entity.Property(x => x.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(32);
            entity.Property(x => x.Address).HasColumnName("address").HasMaxLength(500);
            entity.Property(x => x.IdentityNumber).HasColumnName("identity_number").HasMaxLength(32);
            entity.Property(x => x.PhotoStorageKey).HasColumnName("photo_storage_key").HasMaxLength(400);
            entity.Property(x => x.BankName).HasColumnName("bank_name").HasMaxLength(150);
            entity.Property(x => x.BankAccountNumber).HasColumnName("bank_account_number").HasMaxLength(64);
            entity.Property(x => x.InsuranceNumber).HasColumnName("insurance_number").HasMaxLength(32);
            entity.Property(x => x.TaxCode).HasColumnName("tax_code").HasMaxLength(32);
            entity.Property(x => x.HiredOn).HasColumnName("hired_on");
            entity.Property(x => x.TerminatedOn).HasColumnName("terminated_on");
            entity.HasIndex(x => x.AccountId).HasDatabaseName("ux_nhan_vien_account_id").IsUnique();
            entity.HasIndex(x => x.Code).HasDatabaseName("ux_nhan_vien_code").IsUnique();
            entity.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Position>().WithMany().HasForeignKey(x => x.PositionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EmploymentContract>(entity =>
        {
            entity.ToTable("hop_dong", table =>
            {
                table.HasCheckConstraint("ck_hop_dong_dates", "(end_date IS NULL OR end_date >= start_date) AND (terminated_on IS NULL OR terminated_on >= start_date)");
            });
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.EmployeeId).HasColumnName("employee_id");
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(48);
            entity.Property(x => x.ContractType).HasColumnName("contract_type").HasMaxLength(48);
            entity.Property(x => x.StartDate).HasColumnName("start_date");
            entity.Property(x => x.EndDate).HasColumnName("end_date");
            entity.Property(x => x.TerminatedOn).HasColumnName("terminated_on");
            entity.Property(x => x.BaseSalary).HasColumnName("base_salary").HasPrecision(19, 2);
            entity.Property(x => x.Allowance).HasColumnName("allowance").HasPrecision(19, 2);
            entity.Property(x => x.FileStorageKey).HasColumnName("file_storage_key").HasMaxLength(400);
            entity.HasIndex(x => x.Code).HasDatabaseName("ux_hop_dong_code").IsUnique();
            entity.HasIndex(x => new { x.EmployeeId, x.StartDate }).HasDatabaseName("ix_hop_dong_employee_id_start_date");
            entity.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.ToTable("nhat_ky_hoat_dong");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.ActorAccountId).HasColumnName("actor_account_id");
            entity.Property(x => x.Action).HasColumnName("action").HasMaxLength(100);
            entity.Property(x => x.TargetType).HasColumnName("target_type").HasMaxLength(100);
            entity.Property(x => x.TargetId).HasColumnName("target_id").HasMaxLength(100);
            entity.Property(x => x.Source).HasColumnName("source").HasMaxLength(20);
            entity.Property(x => x.Outcome).HasColumnName("outcome").HasMaxLength(32);
            entity.Property(x => x.ChangedFields).HasColumnName("changed_fields").HasColumnType("longtext");
            entity.Property(x => x.OccurredAt).HasColumnName("occurred_at").HasColumnType("datetime(6)");
            entity.HasIndex(x => new { x.ActorAccountId, x.OccurredAt }).HasDatabaseName("ix_nhat_ky_hoat_dong_actor_account_id_occurred_at");
            entity.HasIndex(x => new { x.TargetType, x.TargetId, x.OccurredAt }).HasDatabaseName("ix_nhat_ky_hoat_dong_target_type_target_id_occurred_at");
            entity.HasOne<Account>().WithMany().HasForeignKey(x => x.ActorAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.ToTable("cham_cong", table =>
            {
                table.HasCheckConstraint("ck_cham_cong_times", "check_out_at IS NULL OR (check_in_at IS NOT NULL AND check_out_at >= check_in_at)");
                table.HasCheckConstraint("ck_cham_cong_overtime", "overtime_minutes >= 0");
            });
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.EmployeeId).HasColumnName("employee_id");
            entity.Property(x => x.WorkDate).HasColumnName("work_date");
            entity.Property(x => x.CheckInAt).HasColumnName("check_in_at").HasColumnType("datetime(6)");
            entity.Property(x => x.CheckOutAt).HasColumnName("check_out_at").HasColumnType("datetime(6)");
            entity.Property(x => x.AdjustmentReason).HasColumnName("adjustment_reason").HasMaxLength(500);
            entity.Property(x => x.OvertimeMinutes).HasColumnName("overtime_minutes");
            entity.Property(x => x.OvertimeStatus).HasColumnName("overtime_status").HasMaxLength(24);
            entity.Property(x => x.OvertimeReviewedByAccountId).HasColumnName("overtime_reviewed_by_account_id");
            entity.Property(x => x.OvertimeReviewedAt).HasColumnName("overtime_reviewed_at").HasColumnType("datetime(6)");
            entity.HasIndex(x => new { x.EmployeeId, x.WorkDate }).HasDatabaseName("ux_cham_cong_employee_id_work_date").IsUnique();
            entity.HasIndex(x => x.WorkDate).HasDatabaseName("ix_cham_cong_work_date");
            entity.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Account>().WithMany().HasForeignKey(x => x.OvertimeReviewedByAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.ToTable("don_nghi_phep", table =>
            {
                table.HasCheckConstraint("ck_don_nghi_phep_dates", "to_date >= from_date");
            });
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.EmployeeId).HasColumnName("employee_id");
            entity.Property(x => x.LeaveType).HasColumnName("leave_type").HasMaxLength(32);
            entity.Property(x => x.FromDate).HasColumnName("from_date");
            entity.Property(x => x.ToDate).HasColumnName("to_date");
            entity.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(500);
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime(6)");
            entity.Property(x => x.ReviewedByAccountId).HasColumnName("reviewed_by_account_id");
            entity.Property(x => x.ReviewedAt).HasColumnName("reviewed_at").HasColumnType("datetime(6)");
            entity.Property(x => x.ReviewNote).HasColumnName("review_note").HasMaxLength(500);
            entity.HasIndex(x => new { x.EmployeeId, x.FromDate, x.ToDate }).HasDatabaseName("ix_don_nghi_phep_employee_id_from_date_to_date");
            entity.HasIndex(x => new { x.Status, x.FromDate }).HasDatabaseName("ix_don_nghi_phep_status_from_date");
            entity.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Account>().WithMany().HasForeignKey(x => x.ReviewedByAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RewardDiscipline>(entity =>
        {
            entity.ToTable("thuong_ky_luat", table =>
            {
                table.HasCheckConstraint("ck_thuong_ky_luat_period", "DAYOFMONTH(period) = 1");
            });
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.EmployeeId).HasColumnName("employee_id");
            entity.Property(x => x.Kind).HasColumnName("kind").HasMaxLength(32);
            entity.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(500);
            entity.Property(x => x.Period).HasColumnName("period");
            entity.Property(x => x.RewardAmount).HasColumnName("reward_amount").HasPrecision(19, 2);
            entity.Property(x => x.DeductionAmount).HasColumnName("deduction_amount").HasPrecision(19, 2);
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            entity.Property(x => x.ReviewedByAccountId).HasColumnName("reviewed_by_account_id");
            entity.Property(x => x.ReviewedAt).HasColumnName("reviewed_at").HasColumnType("datetime(6)");
            entity.HasIndex(x => new { x.EmployeeId, x.Period }).HasDatabaseName("ix_thuong_ky_luat_employee_id_period");
            entity.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Account>().WithMany().HasForeignKey(x => x.ReviewedByAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payroll>(entity =>
        {
            entity.ToTable("bang_luong", table =>
            {
                table.HasCheckConstraint("ck_bang_luong_period", "DAYOFMONTH(period) = 1");
            });
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.EmployeeId).HasColumnName("employee_id");
            entity.Property(x => x.Period).HasColumnName("period");
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            entity.Property(x => x.BaseSalary).HasColumnName("base_salary").HasPrecision(19, 2);
            entity.Property(x => x.Allowance).HasColumnName("allowance").HasPrecision(19, 2);
            entity.Property(x => x.PaidLeaveDays).HasColumnName("paid_leave_days").HasPrecision(7, 2);
            entity.Property(x => x.WorkDays).HasColumnName("work_days").HasPrecision(7, 2);
            entity.Property(x => x.OvertimePay).HasColumnName("overtime_pay").HasPrecision(19, 2);
            entity.Property(x => x.RewardAmount).HasColumnName("reward_amount").HasPrecision(19, 2);
            entity.Property(x => x.InsuranceAmount).HasColumnName("insurance_amount").HasPrecision(19, 2);
            entity.Property(x => x.TaxAmount).HasColumnName("tax_amount").HasPrecision(19, 2);
            entity.Property(x => x.DeductionAmount).HasColumnName("deduction_amount").HasPrecision(19, 2);
            entity.Property(x => x.NetPay).HasColumnName("net_pay").HasPrecision(19, 2);
            entity.Property(x => x.FinalizedAt).HasColumnName("finalized_at").HasColumnType("datetime(6)");
            entity.Property(x => x.PaidAt).HasColumnName("paid_at").HasColumnType("datetime(6)");
            entity.HasIndex(x => new { x.EmployeeId, x.Period }).HasDatabaseName("ux_bang_luong_employee_id_period").IsUnique();
            entity.HasIndex(x => new { x.Period, x.Status }).HasDatabaseName("ix_bang_luong_period_status");
            entity.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<JobPosting>(entity =>
        {
            entity.ToTable("tin_tuyen_dung");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.DepartmentId).HasColumnName("department_id");
            entity.Property(x => x.PositionId).HasColumnName("position_id");
            entity.Property(x => x.Title).HasColumnName("title").HasMaxLength(180);
            entity.Property(x => x.Description).HasColumnName("description").HasColumnType("longtext");
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            entity.Property(x => x.ApplicationDeadline).HasColumnName("application_deadline").HasColumnType("datetime(6)");
            entity.Property(x => x.PublishedAt).HasColumnName("published_at").HasColumnType("datetime(6)");
            entity.HasIndex(x => new { x.Status, x.ApplicationDeadline }).HasDatabaseName("ix_tin_tuyen_dung_status_application_deadline");
            entity.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Position>().WithMany().HasForeignKey(x => x.PositionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Applicant>(entity =>
        {
            entity.ToTable("ung_vien");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.AccountId).HasColumnName("account_id");
            entity.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150);
            entity.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(32);
            entity.Property(x => x.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(x => x.Address).HasColumnName("address").HasMaxLength(500);
            entity.Property(x => x.CvStorageKey).HasColumnName("cv_storage_key").HasMaxLength(400);
            entity.HasIndex(x => x.AccountId).HasDatabaseName("ux_ung_vien_account_id").IsUnique();
            entity.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.ToTable("ho_so_ung_tuyen");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.ApplicantId).HasColumnName("applicant_id");
            entity.Property(x => x.JobPostingId).HasColumnName("job_posting_id");
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.CoverLetter).HasColumnName("cover_letter").HasColumnType("longtext");
            entity.Property(x => x.ExpectedSalary).HasColumnName("expected_salary").HasPrecision(19, 2);
            entity.Property(x => x.CvStorageKey).HasColumnName("cv_storage_key").HasMaxLength(400);
            entity.Property(x => x.AppliedAt).HasColumnName("applied_at").HasColumnType("datetime(6)");
            entity.Property(x => x.AcceptedEmployeeId).HasColumnName("accepted_employee_id");
            entity.HasIndex(x => new { x.JobPostingId, x.Status }).HasDatabaseName("ix_ho_so_ung_tuyen_job_posting_id_status");
            entity.HasIndex(x => x.AcceptedEmployeeId).HasDatabaseName("ux_ho_so_ung_tuyen_accepted_employee_id").IsUnique();
            entity.HasOne<Applicant>().WithMany().HasForeignKey(x => x.ApplicantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<JobPosting>().WithMany().HasForeignKey(x => x.JobPostingId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Employee>().WithMany().HasForeignKey(x => x.AcceptedEmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property<int?>("ActiveSlot").HasColumnName("active_slot")
                .HasComputedColumnSql("CASE WHEN is_active <> 0 THEN 1 ELSE NULL END", stored: true);
            entity.HasIndex(nameof(JobApplication.ApplicantId), nameof(JobApplication.JobPostingId), "ActiveSlot")
                .HasDatabaseName("ux_ho_so_ung_tuyen_active").IsUnique();
        });

        modelBuilder.Entity<Interview>(entity =>
        {
            entity.ToTable("lich_phong_van", table =>
            {
                table.HasCheckConstraint("ck_lich_phong_van_times", "ends_at > starts_at");
            });
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.JobApplicationId).HasColumnName("job_application_id");
            entity.Property(x => x.InterviewerAccountId).HasColumnName("interviewer_account_id");
            entity.Property(x => x.StartsAt).HasColumnName("starts_at").HasColumnType("datetime(6)");
            entity.Property(x => x.EndsAt).HasColumnName("ends_at").HasColumnType("datetime(6)");
            entity.Property(x => x.Location).HasColumnName("location").HasMaxLength(400);
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(24);
            entity.Property(x => x.Notes).HasColumnName("notes").HasColumnType("longtext");
            entity.Property(x => x.Result).HasColumnName("result").HasMaxLength(32);
            entity.HasIndex(x => new { x.InterviewerAccountId, x.StartsAt, x.EndsAt }).HasDatabaseName("ix_lich_phong_van_interviewer_account_id_starts_at_ends_at");
            entity.HasIndex(x => new { x.JobApplicationId, x.StartsAt }).HasDatabaseName("ix_lich_phong_van_job_application_id_starts_at");
            entity.HasOne<JobApplication>().WithMany().HasForeignKey(x => x.JobApplicationId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Account>().WithMany().HasForeignKey(x => x.InterviewerAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("thong_bao");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.CreatedByAccountId).HasColumnName("created_by_account_id");
            entity.Property(x => x.EventKey).HasColumnName("event_key").HasMaxLength(180);
            entity.Property(x => x.Title).HasColumnName("title").HasMaxLength(180);
            entity.Property(x => x.Body).HasColumnName("body").HasColumnType("longtext");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime(6)");
            entity.HasIndex(x => x.EventKey).HasDatabaseName("ux_thong_bao_event_key").IsUnique();
            entity.HasIndex(x => x.CreatedAt).HasDatabaseName("ix_thong_bao_created_at");
            entity.HasOne<Account>().WithMany().HasForeignKey(x => x.CreatedByAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<NotificationRecipient>(entity =>
        {
            entity.ToTable("nguoi_nhan_thong_bao");
            entity.HasKey(x => new { x.NotificationId, x.RecipientAccountId });
            entity.Property(x => x.NotificationId).HasColumnName("notification_id");
            entity.Property(x => x.RecipientAccountId).HasColumnName("recipient_account_id");
            entity.Property(x => x.ReadAt).HasColumnName("read_at").HasColumnType("datetime(6)");
            entity.HasIndex(x => new { x.RecipientAccountId, x.ReadAt }).HasDatabaseName("ix_nguoi_nhan_thong_bao_recipient_account_id_read_at");
            entity.HasOne<Notification>().WithMany().HasForeignKey(x => x.NotificationId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Account>().WithMany().HasForeignKey(x => x.RecipientAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<KnowledgeDocument>(entity =>
        {
            entity.ToTable("tai_lieu_tri_thuc", table =>
            {
                table.HasCheckConstraint("ck_tai_lieu_tri_thuc_dates", "effective_to IS NULL OR effective_to >= effective_from");
                table.HasCheckConstraint("ck_tai_lieu_tri_thuc_version", "version > 0");
            });
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(64);
            entity.Property(x => x.Version).HasColumnName("version");
            entity.Property(x => x.Category).HasColumnName("category").HasMaxLength(100);
            entity.Property(x => x.Title).HasColumnName("title").HasMaxLength(180);
            entity.Property(x => x.Content).HasColumnName("content").HasColumnType("longtext");
            entity.Property(x => x.ExtractedText).HasColumnName("extracted_text").HasColumnType("longtext");
            entity.Property(x => x.FileStorageKey).HasColumnName("file_storage_key").HasMaxLength(400);
            entity.Property(x => x.ProcessingStatus).HasColumnName("processing_status").HasMaxLength(24);
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.EffectiveFrom).HasColumnName("effective_from");
            entity.Property(x => x.EffectiveTo).HasColumnName("effective_to");
            entity.HasIndex(x => new { x.Code, x.Version }).HasDatabaseName("ux_tai_lieu_tri_thuc_code_version").IsUnique();
            entity.HasIndex(x => new { x.IsActive, x.EffectiveFrom, x.EffectiveTo }).HasDatabaseName("ix_tai_lieu_tri_thuc_is_active_effective_from_effective_to");
        });

        modelBuilder.Entity<CompanyForm>(entity =>
        {
            entity.ToTable("bieu_mau_cong_ty", table =>
            {
                table.HasCheckConstraint("ck_bieu_mau_cong_ty_dates", "effective_to IS NULL OR effective_to >= effective_from");
                table.HasCheckConstraint("ck_bieu_mau_cong_ty_version", "version > 0");
            });
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(64);
            entity.Property(x => x.Version).HasColumnName("version");
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(180);
            entity.Property(x => x.Keywords).HasColumnName("keywords").HasMaxLength(500);
            entity.Property(x => x.Description).HasColumnName("description").HasColumnType("longtext");
            entity.Property(x => x.FileStorageKey).HasColumnName("file_storage_key").HasMaxLength(400);
            entity.Property(x => x.OriginalFileName).HasColumnName("original_file_name").HasMaxLength(255);
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.EffectiveFrom).HasColumnName("effective_from");
            entity.Property(x => x.EffectiveTo).HasColumnName("effective_to");
            entity.HasIndex(x => new { x.Code, x.Version }).HasDatabaseName("ux_bieu_mau_cong_ty_code_version").IsUnique();
            entity.HasIndex(x => new { x.IsActive, x.Name }).HasDatabaseName("ix_bieu_mau_cong_ty_is_active_name");
        });

        modelBuilder.Entity<AiChatMessage>(entity =>
        {
            entity.ToTable("lich_su_hoi_thoai_ai");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.AccountId).HasColumnName("account_id");
            entity.Property(x => x.SessionId).HasColumnName("session_id").HasColumnType("char(36)");
            entity.Property(x => x.MessageRole).HasColumnName("message_role").HasMaxLength(24);
            entity.Property(x => x.Content).HasColumnName("content").HasColumnType("longtext");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime(6)");
            entity.HasIndex(x => new { x.AccountId, x.SessionId, x.CreatedAt }).HasDatabaseName("ix_lich_su_hoi_thoai_ai_account_id_session_id_created_at");
            entity.HasIndex(x => new { x.AccountId, x.CreatedAt }).HasDatabaseName("ix_lich_su_hoi_thoai_ai_account_id_created_at");
            entity.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
