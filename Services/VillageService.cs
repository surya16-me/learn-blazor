using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorHttpClientServices.Data;
using BlazorHttpClientServices.Dto;
using Microsoft.EntityFrameworkCore;

namespace BlazorHttpClientServices.Services
{
    public class VillageService
    {
        private readonly AppDbContext _db;
        public VillageService(AppDbContext context)
        {
            _db = context;
        }
        public async Task<List<ResVillageDto>> GetAllVillageDtosAsync()
        {
            var q = CreateBaseQuery();
            return await q.ToListAsync();
        }

        public IQueryable<ResVillageDto> QueryVillageDtos(string? search = null)
        {
            var q = CreateBaseQuery();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                q = q.Where(v =>
                    EF.Functions.Like(v.VillageName, $"%{search}%") ||
                    EF.Functions.Like(v.DistrictName, $"%{search}%") ||
                    EF.Functions.Like(v.RegencyName, $"%{search}%") ||
                    EF.Functions.Like(v.ProvinceName, $"%{search}%")
                );
            }

            return q;
        }
        private IQueryable<ResVillageDto> CreateBaseQuery()
        {
            var q = from v in _db.Villages.AsNoTracking()
                    join d in _db.Districts.AsNoTracking() on v.DistrictId equals d.Id
                    join r in _db.Regencies.AsNoTracking() on d.RegencyId equals r.Id
                    join p in _db.Provinces.AsNoTracking() on r.ProvinceId equals p.Id
                    select new ResVillageDto
                    {
                        VillageId = v.Id,
                        VillageName = v.Name,
                        DistrictId = d.Id,
                        DistrictName = d.Name,
                        RegencyId = r.Id,
                        RegencyName = r.Name,
                        ProvinceId = p.Id,
                        ProvinceName = p.Name
                    };

            return q;
        }
        public async Task<List<ResDistrictLookupDto>> GetDistrictLookupAsync()
        {
            var q = from d in _db.Districts.AsNoTracking()
                    join r in _db.Regencies.AsNoTracking() on d.RegencyId equals r.Id
                    join p in _db.Provinces.AsNoTracking() on r.ProvinceId equals p.Id
                    select new ResDistrictLookupDto
                    {
                        DistrictId = d.Id,
                        DistrictName = d.Name,
                        RegencyName = r.Name,
                        ProvinceName = p.Name
                    };

            return await q
                .OrderBy(a => a.ProvinceName)
                .ThenBy(a => a.RegencyName)
                .ThenBy(a => a.DistrictName)
                .ToListAsync();
        }
        public async Task<bool> EditVillageAsync(ReqEditVillageDto dto)
        {
            if (dto == null) return false;
            var village = await _db.Villages.FindAsync(dto.VillageId);
            if (village == null) return false;

            village.Name = dto.VillageName;
            village.DistrictId = dto.DistrictId;

            _db.Villages.Update(village);
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<ResVillageDto?> GetVillageDtoByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            var q = from v in _db.Villages.AsNoTracking()
                    join d in _db.Districts.AsNoTracking() on v.DistrictId equals d.Id
                    join r in _db.Regencies.AsNoTracking() on d.RegencyId equals r.Id
                    join p in _db.Provinces.AsNoTracking() on r.ProvinceId equals p.Id
                    where v.Id == id
                    select new ResVillageDto
                    {
                        VillageId = v.Id,
                        VillageName = v.Name,
                        DistrictId = d.Id,
                        DistrictName = d.Name,
                        RegencyId = r.Id,
                        RegencyName = r.Name,
                        ProvinceId = p.Id,
                        ProvinceName = p.Name
                    };
            return await q.FirstOrDefaultAsync();
        }
        public async Task<bool> DeleteVillageAsync(string villageId)
        {
            if (string.IsNullOrWhiteSpace(villageId)) return false;
            var village = await _db.Villages.FindAsync(villageId);
            if (village == null) return false;
            _db.Villages.Remove(village);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}