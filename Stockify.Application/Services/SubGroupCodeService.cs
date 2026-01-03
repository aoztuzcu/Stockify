using Stockify.Application.DTOs;
using Stockify.Domain.Entities;
using Stockify.Domain.Interfaces;

namespace Stockify.Application.Services;

public interface ISubGroupCodeService
{
    Task<IEnumerable<SubGroupCodeDto>> GetAllSubGroupCodesAsync();
    Task<IEnumerable<SubGroupCodeDto>> GetSubGroupCodesByGroupIdAsync(int groupId);
    Task<SubGroupCodeDto?> GetSubGroupCodeByIdAsync(int id);
    Task<int> CreateSubGroupCodeAsync(SubGroupCodeDto dto);
    Task UpdateSubGroupCodeAsync(SubGroupCodeDto dto);
    Task DeleteSubGroupCodeAsync(int id);
}

public class SubGroupCodeService : ISubGroupCodeService
{
    private readonly IUnitOfWork _unitOfWork;

    public SubGroupCodeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<SubGroupCodeDto>> GetAllSubGroupCodesAsync()
    {
        var subGroupCodes = await _unitOfWork.SubGroupCodes.GetActiveSubGroupCodesAsync();
        return subGroupCodes.Select(MapToDto);
    }

    public async Task<IEnumerable<SubGroupCodeDto>> GetSubGroupCodesByGroupIdAsync(int groupId)
    {
        var subGroupCodes = await _unitOfWork.SubGroupCodes.GetByGroupCodeIdAsync(groupId);
        return subGroupCodes.Select(MapToDto);
    }

    public async Task<SubGroupCodeDto?> GetSubGroupCodeByIdAsync(int id)
    {
        var subGroupCode = await _unitOfWork.SubGroupCodes.GetByIdAsync(id);
        return subGroupCode != null ? MapToDto(subGroupCode) : null;
    }

    public async Task<int> CreateSubGroupCodeAsync(SubGroupCodeDto dto)
    {
        var subGroupCode = new SubGroupCode
        {
            GroupCodeId = dto.GroupCodeId,
            Code = dto.Code,
            Name = dto.Name,
            Description = dto.Description,
            IsActive = dto.IsActive
        };

        await _unitOfWork.SubGroupCodes.AddAsync(subGroupCode);
        await _unitOfWork.CompleteAsync();
        return subGroupCode.Id;
    }

    public async Task UpdateSubGroupCodeAsync(SubGroupCodeDto dto)
    {
        var subGroupCode = await _unitOfWork.SubGroupCodes.GetByIdAsync(dto.Id);
        if (subGroupCode == null) throw new Exception("Sub group code not found");

        subGroupCode.GroupCodeId = dto.GroupCodeId;
        subGroupCode.Code = dto.Code;
        subGroupCode.Name = dto.Name;
        subGroupCode.Description = dto.Description;
        subGroupCode.IsActive = dto.IsActive;

        _unitOfWork.SubGroupCodes.Update(subGroupCode);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteSubGroupCodeAsync(int id)
    {
        var subGroupCode = await _unitOfWork.SubGroupCodes.GetByIdAsync(id);
        if (subGroupCode == null) throw new Exception("Sub group code not found");

        subGroupCode.IsActive = false;
        _unitOfWork.SubGroupCodes.Update(subGroupCode);
        await _unitOfWork.CompleteAsync();
    }

    private static SubGroupCodeDto MapToDto(SubGroupCode subGroupCode)
    {
        return new SubGroupCodeDto
        {
            Id = subGroupCode.Id,
            GroupCodeId = subGroupCode.GroupCodeId,
            GroupCodeName = subGroupCode.GroupCode?.Name ?? "",
            Code = subGroupCode.Code,
            Name = subGroupCode.Name,
            Description = subGroupCode.Description,
            IsActive = subGroupCode.IsActive,
            ProductCount = subGroupCode.Products?.Count ?? 0
        };
    }
}
