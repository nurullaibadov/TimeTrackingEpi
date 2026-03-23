using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Exceptions;
using TimeTracking.Application.Interfaces.Repositories;
using TimeTracking.Domain.Entities;
namespace TimeTracking.API.Controllers;
[Authorize(Roles="Admin,SuperAdmin,Manager")]
public class ClientsController : BaseController
{
    private readonly IUnitOfWork _uow;
    public ClientsController(IUnitOfWork uow) { _uow=uow; }
    [HttpGet] public async Task<ActionResult<ApiResponse<IEnumerable<ClientDto>>>> GetAll() { var cs=await _uow.Clients.Query().Where(c=>!c.IsDeleted&&c.IsActive).OrderBy(c=>c.Name).ToListAsync(); return Ok(ApiResponse<IEnumerable<ClientDto>>.Ok(cs.Select(Map))); }
    [HttpGet("{id:guid}")] public async Task<ActionResult<ApiResponse<ClientDto>>> GetById(Guid id) { var c=await _uow.Clients.GetClientWithProjectsAsync(id)??throw new NotFoundException("Client",id); return Ok(ApiResponse<ClientDto>.Ok(Map(c))); }
    [HttpPost] public async Task<ActionResult<ApiResponse<ClientDto>>> Create([FromBody] ClientDto dto) { var c=new Client{Name=dto.Name,Email=dto.Email,Phone=dto.Phone,Address=dto.Address,ContactPerson=dto.ContactPerson,IsActive=true}; await _uow.Clients.AddAsync(c); await _uow.SaveChangesAsync(); return CreatedAtAction(nameof(GetById),new{id=c.Id},ApiResponse<ClientDto>.Ok(Map(c),"Created.")); }
    [HttpPut("{id:guid}")] public async Task<ActionResult<ApiResponse<ClientDto>>> Update(Guid id,[FromBody] ClientDto dto) { var c=await _uow.Clients.GetByIdAsync(id)??throw new NotFoundException("Client",id); c.Name=dto.Name;c.Email=dto.Email;c.Phone=dto.Phone;c.Address=dto.Address;c.ContactPerson=dto.ContactPerson; await _uow.Clients.UpdateAsync(c); await _uow.SaveChangesAsync(); return Ok(ApiResponse<ClientDto>.Ok(Map(c),"Updated.")); }
    [HttpDelete("{id:guid}")] public async Task<ActionResult<ApiResponse>> Delete(Guid id) { await _uow.Clients.SoftDeleteAsync(id); await _uow.SaveChangesAsync(); return Ok(ApiResponse.Ok("Deleted.")); }
    private static ClientDto Map(Client c) => new(){Id=c.Id,Name=c.Name,Email=c.Email,Phone=c.Phone,Address=c.Address,ContactPerson=c.ContactPerson,IsActive=c.IsActive};
}
