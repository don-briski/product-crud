using System;
using Product_crud.DTO;

namespace Product_crud.Interface;

public interface IAuthservise
{
    // Task<string> HashPassword(string password);
    // bool VerifyPassword(string password, string hashedPassword);
    Task<AuthResponseDTO?> RegisterAsync(RegisterDTO registerDTO);
    Task<AuthResponseDTO?> LoginAsync(LoginDTO loginDTO);
    Task<bool> UserExistsAsync(string username, string email);

}
