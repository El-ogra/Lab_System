using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Lab_System.Data;
using Lab_System.Models;

namespace Lab_System.Services;

public class TestTypesService : ITestTypesService
{
    private readonly LabSystemDbContext _context;

    public TestTypesService(LabSystemDbContext context)
    {
        _context = context;
    }

    #region البيانات المساعدة (Auxiliary Data)

    public async Task<IEnumerable<TestCategory>> GetCategoriesAsync(bool includeInactive = false)
    {
        IQueryable<TestCategory> query = _context.TestCategories;
        if (!includeInactive) query = query.Where(c => c.IsActive);
        return await query.OrderBy(c => c.SortOrder).ToListAsync();
    }

    public async Task SaveCategoryAsync(TestCategory category)
    {
        category.UpdatedAt = DateTime.Now;
        if (category.CategoryId == 0)
        {
            category.CreatedAt = DateTime.Now;
            _context.TestCategories.Add(category);
        }
        else
        {
            _context.TestCategories.Update(category);
        }
        await _context.SaveChangesAsync();
    }

    public async Task SoftDeleteCategoryAsync(int id)
    {
        var category = await _context.TestCategories.FindAsync(id);
        if (category != null)
        {
            category.IsActive = false;
            category.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<MeasurementUnit>> GetUnitsAsync(bool includeInactive = false)
    {
        IQueryable<MeasurementUnit> query = _context.MeasurementUnits;
        if (!includeInactive) query = query.Where(u => u.IsActive);
        return await query.OrderBy(u => u.SortOrder).ToListAsync();
    }

    public async Task SaveUnitAsync(MeasurementUnit unit)
    {
        unit.UpdatedAt = DateTime.Now;
        if (unit.UnitId == 0)
        {
            unit.CreatedAt = DateTime.Now;
            _context.MeasurementUnits.Add(unit);
        }
        else
        {
            _context.MeasurementUnits.Update(unit);
        }
        await _context.SaveChangesAsync();
    }

    public async Task SoftDeleteUnitAsync(int id)
    {
        var unit = await _context.MeasurementUnits.FindAsync(id);
        if (unit != null)
        {
            unit.IsActive = false;
            unit.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<TubeType>> GetTubesAsync(bool includeInactive = false)
    {
        IQueryable<TubeType> query = _context.TubeTypes;
        if (!includeInactive) query = query.Where(t => t.IsActive);
        return await query.OrderBy(t => t.SortOrder).ToListAsync();
    }

    public async Task SaveTubeAsync(TubeType tube)
    {
        tube.UpdatedAt = DateTime.Now;
        if (tube.TubeTypeId == 0)
        {
            tube.CreatedAt = DateTime.Now;
            _context.TubeTypes.Add(tube);
        }
        else
        {
            _context.TubeTypes.Update(tube);
        }
        await _context.SaveChangesAsync();
    }

    public async Task SoftDeleteTubeAsync(int id)
    {
        var tube = await _context.TubeTypes.FindAsync(id);
        if (tube != null)
        {
            tube.IsActive = false;
            tube.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<DoctorsEntity>> GetContractorsAsync(bool includeInactive = false)
    {
        IQueryable<DoctorsEntity> query = _context.DoctorsEntities;
        if (!includeInactive) query = query.Where(e => e.IsActive);
        return await query.OrderBy(e => e.EntityName).ToListAsync();
    }

    public async Task SaveContractorAsync(DoctorsEntity entity)
    {
        entity.UpdatedAt = DateTime.Now;
        if (entity.EntityId == 0)
        {
            entity.CreatedAt = DateTime.Now;
            _context.DoctorsEntities.Add(entity);
        }
        else
        {
            _context.DoctorsEntities.Update(entity);
        }
        await _context.SaveChangesAsync();
    }

    public async Task SoftDeleteContractorAsync(int id)
    {
        var entity = await _context.DoctorsEntities.FindAsync(id);
        if (entity != null)
        {
            entity.IsActive = false;
            entity.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<AccountType>> GetAccountTypesAsync(bool includeInactive = false)
    {
        IQueryable<AccountType> query = _context.AccountTypes;
        if (!includeInactive) query = query.Where(a => a.IsActive);
        return await query.OrderBy(a => a.SortOrder).ToListAsync();
    }

    public async Task<IEnumerable<DoctorsEntity>> GetDoctorsAsync(bool includeInactive = false)
    {
        IQueryable<DoctorsEntity> query = _context.DoctorsEntities;
        if (!includeInactive) query = query.Where(e => e.IsActive);
        // يمكن هنا إضافة فلترة للأطباء فقط إذا كان هناك حقل يميزهم، حالياً الكيان موحد
        return await query.OrderBy(e => e.EntityName).ToListAsync();
    }

    #endregion

    #region التحاليل (Simple & Compound Tests)

    public async Task<IEnumerable<TestType>> GetTestsAsync(bool? isCompound = null, bool includeInactive = false)
    {
        IQueryable<TestType> query = _context.TestTypes
            .Include(t => t.Category)
            .Include(t => t.Unit)
            .Include(t => t.TubeType);

        if (!includeInactive) query = query.Where(t => t.IsActive);
        if (isCompound != null) query = query.Where(t => t.IsCompound == isCompound);

        return await query.OrderBy(t => t.Category.SortOrder).ThenBy(t => t.SortOrder).ToListAsync();
    }

    public async Task<TestType?> GetTestByIdWithDetailsAsync(int id)
    {
        return await _context.TestTypes
            .Include(t => t.Category)
            .Include(t => t.Unit)
            .Include(t => t.TubeType)
            .Include(t => t.TestPrices).ThenInclude(tp => tp.AccountType)
            .Include(t => t.TestPrices).ThenInclude(tp => tp.Entity)
            .Include(t => t.NormalRanges)
            .Include(t => t.CompoundTestComponentTestTypes).ThenInclude(c => c.SubCompoundTest)
            .Include(t => t.CompoundTestComponentTestTypes).ThenInclude(c => c.Unit)
            .FirstOrDefaultAsync(t => t.TestTypeId == id);
    }

    public async Task SaveTestTypeAsync(TestType testType)
    {
        testType.UpdatedAt = DateTime.Now;
        if (testType.TestTypeId == 0)
        {
            testType.CreatedAt = DateTime.Now;
            _context.TestTypes.Add(testType);
        }
        else
        {
            // For updates, we usually need to handle children carefully if they were modified in UI
            // Assuming the UI provides the full object with tracking or we handle it here
            _context.TestTypes.Update(testType);
        }
        await _context.SaveChangesAsync();
    }

    public async Task SoftDeleteTestTypeAsync(int id)
    {
        var testType = await _context.TestTypes.FindAsync(id);
        if (testType != null)
        {
            testType.IsActive = false;
            testType.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }

    #endregion
}
