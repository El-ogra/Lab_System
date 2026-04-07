using System;
using System.Collections.Generic;
using Lab_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Data;

public partial class LabSystemDbContext : DbContext
{
    public LabSystemDbContext()
    {
    }

    public LabSystemDbContext(DbContextOptions<LabSystemDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccountType> AccountTypes { get; set; }

    public virtual DbSet<CompoundTestComponent> CompoundTestComponents { get; set; }

    public virtual DbSet<CompoundTestResult> CompoundTestResults { get; set; }

    public virtual DbSet<DoctorsEntity> DoctorsEntities { get; set; }

    public virtual DbSet<MeasurementUnit> MeasurementUnits { get; set; }

    public virtual DbSet<NormalRange> NormalRanges { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<PatientTest> PatientTests { get; set; }

    public virtual DbSet<SimpleTestResult> SimpleTestResults { get; set; }

    public virtual DbSet<TestCategory> TestCategories { get; set; }

    public virtual DbSet<TestPrice> TestPrices { get; set; }

    public virtual DbSet<TestType> TestTypes { get; set; }

    public virtual DbSet<Title> Titles { get; set; }

    public virtual DbSet<TubeType> TubeTypes { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("uuid-ossp");

        modelBuilder.Entity<AccountType>(entity =>
        {
            entity.HasKey(e => e.AccountTypeId).HasName("account_types_pkey");

            entity.ToTable("account_types", tb => tb.HasComment("أنواع الحساب مثل مجاني واقتصادي وحر وطبيب متعاقد"));

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RequiresEntity)
                .HasDefaultValue(false)
                .HasComment("هل يتطلب هذا النوع اختيار جهة متعاقدة محددة");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<CompoundTestComponent>(entity =>
        {
            entity.HasKey(e => e.ComponentId).HasName("compound_test_components_pkey");

            entity.ToTable("compound_test_components", tb => tb.HasComment("مكونات التحاليل المركبة"));

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActiveByDefault)
                .HasDefaultValue(true)
                .HasComment("القيمة الافتراضية لتفعيل إدخال نتيجة هذا المكون");
            entity.Property(e => e.ShowSubCompoundHeader)
                .HasDefaultValue(true)
                .HasComment("TRUE = يظهر اسم المركب الفرعي ثم مكوناته | FALSE = تظهر المكونات مباشرة");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.SubCompoundTestId).HasComment("إذا كان المكون نفسه تحليلاً مركباً");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.SubCompoundTest).WithMany(p => p.CompoundTestComponentSubCompoundTests).HasConstraintName("compound_test_components_sub_compound_test_id_fkey");

            entity.HasOne(d => d.TestType).WithMany(p => p.CompoundTestComponentTestTypes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("compound_test_components_test_type_id_fkey");

            entity.HasOne(d => d.Unit).WithMany(p => p.CompoundTestComponents)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("compound_test_components_unit_id_fkey");
        });

        modelBuilder.Entity<CompoundTestResult>(entity =>
        {
            entity.HasKey(e => e.ResultId).HasName("compound_test_results_pkey");

            entity.ToTable("compound_test_results", tb => tb.HasComment("نتائج مكونات التحاليل المركبة"));

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsIncluded)
                .HasDefaultValue(true)
                .HasComment("هل يُدخل ويُطبع نتيجة هذا المكون لهذا المريض بالتحديد");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.AppliedRange).WithMany(p => p.CompoundTestResults).HasConstraintName("compound_test_results_applied_range_id_fkey");

            entity.HasOne(d => d.Component).WithMany(p => p.CompoundTestResults)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("compound_test_results_component_id_fkey");

            entity.HasOne(d => d.PatientTest).WithMany(p => p.CompoundTestResults)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("compound_test_results_patient_test_id_fkey");
        });

        modelBuilder.Entity<DoctorsEntity>(entity =>
        {
            entity.HasKey(e => e.EntityId).HasName("doctors_entities_pkey");

            entity.ToTable("doctors_entities", tb => tb.HasComment("الأطباء وجهات التحويل والتعاقد كيان موحد"));

            entity.Property(e => e.CommissionRate).HasComment("النسبة المئوية من إجمالي تحاليل المريض");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.EntityDetails).HasComment("تفاصيل الجهة لجهات التعاقد");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<MeasurementUnit>(entity =>
        {
            entity.HasKey(e => e.UnitId).HasName("measurement_units_pkey");

            entity.ToTable("measurement_units", tb => tb.HasComment("وحدات القياس مثل mg/dL و g/L و IU/L"));

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<NormalRange>(entity =>
        {
            entity.HasKey(e => e.RangeId).HasName("normal_ranges_pkey");

            entity.ToTable("normal_ranges", tb => tb.HasComment("المعدلات الطبيعية للتحاليل والمكونات حسب الجنس والعمر"));

            entity.Property(e => e.AgeFromDays)
                .HasDefaultValue(0)
                .HasComment("العمر الأدنى بالأيام لتوحيد المقارنة");
            entity.Property(e => e.AgeToDays)
                .HasDefaultValue(99999)
                .HasComment("العمر الأقصى بالأيام");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Gender)
                .HasDefaultValueSql("'B'::bpchar")
                .HasComment("M=ذكر | F=أنثى | B=كلاهما");
            entity.Property(e => e.ResultType)
                .HasDefaultValueSql("'numeric'::character varying")
                .HasComment("numeric=رقمي | text=نصي | both=كلاهما | none=بدون معدل");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.Component).WithMany(p => p.NormalRanges).HasConstraintName("normal_ranges_component_id_fkey");

            entity.HasOne(d => d.TestType).WithMany(p => p.NormalRanges).HasConstraintName("normal_ranges_test_type_id_fkey");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.PatientId).HasName("patients_pkey");

            entity.ToTable("patients", tb => tb.HasComment("بيانات المرضى الرئيسية"));

            entity.Property(e => e.AgeInDays).HasComment("العمر بالأيام محسوب تلقائياً للمقارنة مع المعدلات الطبيعية");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.DiscountAmount).HasDefaultValueSql("0");
            entity.Property(e => e.DiscountValue).HasDefaultValueSql("0");
            entity.Property(e => e.PatientCode).HasComment("الرقم التعريفي بصيغة YYYYMMDDNNN مثل 20260406003");
            entity.Property(e => e.PatientStatus)
                .HasDefaultValueSql("'waiting_results'::character varying")
                .HasComment("waiting_results | entering_results | waiting_review | printing | waiting_delivery | completed");
            entity.Property(e => e.ReferringDoctorFreeText).HasComment("اسم الطبيب المحول إذا لم يكن مسجلاً في النظام");
            entity.Property(e => e.RemainingAmount).HasComment("موجب = متبقي للمعمل على المريض | سالب = المعمل مدين للمريض");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.AccountType).WithMany(p => p.Patients)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("patients_account_type_id_fkey");

            entity.HasOne(d => d.ContractedEntity).WithMany(p => p.PatientContractedEntities).HasConstraintName("patients_contracted_entity_id_fkey");

            entity.HasOne(d => d.ReferringDoctor).WithMany(p => p.PatientReferringDoctors).HasConstraintName("patients_referring_doctor_id_fkey");

            entity.HasOne(d => d.Title).WithMany(p => p.Patients).HasConstraintName("patients_title_id_fkey");
        });

        modelBuilder.Entity<PatientTest>(entity =>
        {
            entity.HasKey(e => e.PatientTestId).HasName("patient_tests_pkey");

            entity.ToTable("patient_tests", tb => tb.HasComment("التحاليل المختارة لكل مريض"));

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsPrinted).HasDefaultValue(false);
            entity.Property(e => e.PriceAtTime).HasComment("السعر وقت الإضافة محفوظ لأن الأسعار قد تتغير");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.Patient).WithMany(p => p.PatientTests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("patient_tests_patient_id_fkey");

            entity.HasOne(d => d.TestType).WithMany(p => p.PatientTests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("patient_tests_test_type_id_fkey");
        });

        modelBuilder.Entity<SimpleTestResult>(entity =>
        {
            entity.HasKey(e => e.ResultId).HasName("simple_test_results_pkey");

            entity.ToTable("simple_test_results", tb => tb.HasComment("نتائج التحاليل البسيطة"));

            entity.Property(e => e.AbnormalFlag).HasComment("H = أعلى من الحد الأعلى | L = أقل من الحد الأدنى");
            entity.Property(e => e.AppliedRangeId).HasComment("المعدل الطبيعي المُطبق محفوظ للتوثيق");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.AppliedRange).WithMany(p => p.SimpleTestResults).HasConstraintName("simple_test_results_applied_range_id_fkey");

            entity.HasOne(d => d.PatientTest).WithMany(p => p.SimpleTestResults)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("simple_test_results_patient_test_id_fkey");
        });

        modelBuilder.Entity<TestCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("test_categories_pkey");

            entity.ToTable("test_categories", tb => tb.HasComment("فئات التحاليل مثل كيمياء وسيرولوجي وهيماتولوجي"));

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasComment("تفعيل أو تعطيل الفئة");
            entity.Property(e => e.SortOrder)
                .HasDefaultValue(0)
                .HasComment("ترتيب الظهور في القوائم");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<TestPrice>(entity =>
        {
            entity.HasKey(e => e.PriceId).HasName("test_prices_pkey");

            entity.ToTable("test_prices", tb => tb.HasComment("أسعار التحاليل لكل نوع حساب أو جهة متعاقدة"));

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.AccountType).WithMany(p => p.TestPrices).HasConstraintName("test_prices_account_type_id_fkey");

            entity.HasOne(d => d.Entity).WithMany(p => p.TestPrices).HasConstraintName("test_prices_entity_id_fkey");

            entity.HasOne(d => d.TestType).WithMany(p => p.TestPrices)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("test_prices_test_type_id_fkey");
        });

        modelBuilder.Entity<TestType>(entity =>
        {
            entity.HasKey(e => e.TestTypeId).HasName("test_types_pkey");

            entity.ToTable("test_types", tb => tb.HasComment("أنواع التحاليل البسيطة والمركبة"));

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsCompound)
                .HasDefaultValue(false)
                .HasComment("FALSE = تحليل بسيط | TRUE = تحليل مركب");
            entity.Property(e => e.NameBarcode).HasComment("الاسم في الباركود الملصق على الأنبوبة");
            entity.Property(e => e.NameFinancial).HasComment("الاسم في التقارير المالية والإحصائية");
            entity.Property(e => e.NameList).HasComment("الاسم في قوائم الاختيار عند إضافة تحليل للمريض");
            entity.Property(e => e.NameReceipt).HasComment("الاسم في إيصال الاستلام");
            entity.Property(e => e.NameReport).HasComment("الاسم في تقرير النتائج");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.Category).WithMany(p => p.TestTypes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("test_types_category_id_fkey");

            entity.HasOne(d => d.TubeType).WithMany(p => p.TestTypes).HasConstraintName("test_types_tube_type_id_fkey");

            entity.HasOne(d => d.Unit).WithMany(p => p.TestTypes).HasConstraintName("test_types_unit_id_fkey");
        });

        modelBuilder.Entity<Title>(entity =>
        {
            entity.HasKey(e => e.TitleId).HasName("titles_pkey");

            entity.ToTable("titles", tb => tb.HasComment("ألقاب المرضى مثل السيد والسيدة والطفل"));

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Gender).HasComment("الجنس المرتبط باللقب للمساعدة في التعبئة التلقائية");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
        });

        modelBuilder.Entity<TubeType>(entity =>
        {
            entity.HasKey(e => e.TubeTypeId).HasName("tube_types_pkey");

            entity.ToTable("tube_types", tb => tb.HasComment("أنواع أنابيب سحب الدم لطباعة الباركود"));

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.TubeColor).HasComment("لون الأنبوبة للتمييز البصري");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
