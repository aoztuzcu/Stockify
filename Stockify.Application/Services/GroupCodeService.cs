using Stockify.Application.DTOs;
using Stockify.Domain.Entities;
using Stockify.Domain.Interfaces;

namespace Stockify.Application.Services;

public interface IGroupCodeService
{
    Task<IEnumerable<GroupCodeDto>> GetAllGroupCodesAsync();
    Task<GroupCodeDto?> GetGroupCodeByIdAsync(int id);
    Task<int> CreateGroupCodeAsync(GroupCodeDto dto);
    Task UpdateGroupCodeAsync(GroupCodeDto dto);
    Task DeleteGroupCodeAsync(int id);
}

public class GroupCodeService : IGroupCodeService
{
    private readonly IUnitOfWork _unitOfWork;

    public GroupCodeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<GroupCodeDto>> GetAllGroupCodesAsync()
    {
        var groupCodes = await _unitOfWork.GroupCodes.GetActiveGroupCodesAsync();
        return groupCodes.Select(MapToDto);
    }

    public async Task<GroupCodeDto?> GetGroupCodeByIdAsync(int id)
    {
        var groupCode = await _unitOfWork.GroupCodes.GetByIdAsync(id);
        return groupCode != null ? MapToDto(groupCode) : null;
    }

    public async Task<int> CreateGroupCodeAsync(GroupCodeDto dto)
    {
        var groupCode = new GroupCode
        {
            Code = dto.Code,
            Name = dto.Name,
            Description = dto.Description,
            IsActive = dto.IsActive
        };

        await _unitOfWork.GroupCodes.AddAsync(groupCode);
        await _unitOfWork.CompleteAsync();
        return groupCode.Id;
    }

    public async Task UpdateGroupCodeAsync(GroupCodeDto dto)
    {
        var groupCode = await _unitOfWork.GroupCodes.GetByIdAsync(dto.Id);
        if (groupCode == null) throw new Exception("Group code not found");

        groupCode.Code = dto.Code;
        groupCode.Name = dto.Name;
        groupCode.Description = dto.Description;
        groupCode.IsActive = dto.IsActive;

        _unitOfWork.GroupCodes.Update(groupCode);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteGroupCodeAsync(int id)
    {
        var groupCode = await _unitOfWork.GroupCodes.GetByIdAsync(id);
        if (groupCode == null) throw new Exception("Group code not found");

        groupCode.IsActive = false;
        _unitOfWork.GroupCodes.Update(groupCode);
        await _unitOfWork.CompleteAsync();
    }

    private static GroupCodeDto MapToDto(GroupCode groupCode)
    {
        return new GroupCodeDto
        {
            Id = groupCode.Id,
            Code = groupCode.Code,
            Name = groupCode.Name,
            Description = groupCode.Description,
            IsActive = groupCode.IsActive,
            ProductCount = groupCode.Products?.Count ?? 0
        };
    }
}
