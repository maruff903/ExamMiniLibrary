using Application.DTOs.Members;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Application.Results;
using Domain.Enteties;

namespace Application.Service;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;

    public MemberService(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }

    public async Task<Result<MemberDto>> CreateMemberAsync(CreateMemberDto dto)
    {
        var member = new Member
        {
            FullName = dto.FullName,
            Email = dto.Email
        };

        await _memberRepository.AddAsync(member);

        var result = new MemberDto
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email
        };

        return Result<MemberDto>.Success(result);
    }

    public async Task<Result<bool>> DeleteMemberAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);

        if (member == null)
        {
            return Result<bool>.Failure("Member not found");
        }

        await _memberRepository.DeleteAsync(member);

        return Result<bool>.Success(true);
    }

    public async Task<Result<List<MemberDto>>> GetAllMemberAsync()
    {
        var members = await _memberRepository.GetAllAsync();

        var result = members.Select(x => new MemberDto
        {
            Id = x.Id,
            FullName = x.FullName,
            Email = x.Email
        }).ToList();

        return Result<List<MemberDto>>.Success(result);
    }

    public async Task<Result<MemberDto>> GetMemberByIdAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);

        if (member == null)
        {
            return Result<MemberDto>.Failure("Member not found");
        }

        var result = new MemberDto
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email
        };

        return Result<MemberDto>.Success(result);
    }

    public async Task<Result<List<TopReaderDto>>> GetTopReadersAsync()
    {
        var members = await _memberRepository.GetAllAsync();

        var result = members.Select(x => new TopReaderDto
        {
            MemberId = x.Id,
            FullName = x.FullName
        }).ToList();

        return Result<List<TopReaderDto>>.Success(result);
    }

    public async Task<Result<MemberDto>> UpdateMemberAsync(int id, UpdateMemberDto dto)
    {
        var member = await _memberRepository.GetByIdAsync(id);

        if (member == null)
        {
            return Result<MemberDto>.Failure("Member not found");
        }

        member.FullName = dto.FullName;
        member.Email = dto.Email;

        await _memberRepository.UpdateAsync(member);

        var result = new MemberDto
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email
        };

        return Result<MemberDto>.Success(result);
    }
}