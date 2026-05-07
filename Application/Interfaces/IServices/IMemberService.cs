using Application.DTOs.Members;
using Application.Results;

namespace Application.Interfaces.IServices;

public interface IMemberService
{
    Task<Result<MemberDto>> CreateMemberAsync(CreateMemberDto dto);
    Task<Result<List<MemberDto>>> GetAllMemberAsync();
    Task<Result<MemberDto>> GetMemberByIdAsync(int id);
    Task<Result<MemberDto>> UpdateMemberAsync(int id, UpdateMemberDto dto);
    Task<Result<bool>> DeleteMemberAsync(int id);
    Task<Result<List<TopReaderDto>>> GetTopReadersAsync();
}
