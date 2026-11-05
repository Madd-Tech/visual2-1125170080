using System;
using System.Collections.Generic;
using System.Text;
using Google.Apis.Auth;
using Microsoft.EntityFrameworkCore;

//using Microsoft.VisualBasic.ApplicationServices;
using visual2_1125170080.Data;
using visual2_1125170080.Models;

namespace visual2_1125170080.Services
{
    public interface IUserServices
    {
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(Guid id);
        Task<User?> GetUserByEmail(string email);
        Task AddOrUpdateSync(User user);
        Task DeleteAsync(Guid id);
        Task InsertSeed();
        Task<User> RegistByGmail(GoogleJsonWebSignature.Payload signedParameter);
    }
    public class UserServices : IUserServices
         {
        private readonly AppDbContext db;
        private readonly User operatorUser;

        public UserServices(AppDbContext dbPassing, User operatorUserPassing)
        {
            db = dbPassing;
            operatorUser = operatorUserPassing;
        }

        public async Task AddOrUpdateSync(User user)
        {
            if (user.Id == Guid.Empty)
            {
                await db.Users.AddAsync(user);
            }
            else
            {
                User existingUser = await db.Users.FindAsync(user.Id);
                if (existingUser == null)
                {
                    await db.Users.AddAsync(user);
                }
                else
                {
                    db.Users.Update(user);
                }
            }

            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            User existingUser = await db.Users.FindAsync(id);
            if (existingUser != null)
            {
                db.Users.Update(existingUser);
                await db.SaveChangesAsync();
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            List<User> users = await db.Users.ToListAsync();
            return users;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await db.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await db.Users.FindAsync(id);
        }

        public async Task InsertSeed()
        {
            User user = await db.Users.FirstOrDefaultAsync(u => u.Username == "A");
            if (user == null)
            {
                Role role = await db.Roles.FirstOrDefaultAsync(r => r.Name == "Master System");
                user = new User
                {
                    Username = "A",
                    PasswordHash ="admin",
                    PasswordSalt = Encoding.UTF8.GetBytes("salt"),
                    Email = "1125170080@global.ac.id",
                    CreateAt = DateTime.UtcNow,
                    IsSystemMaster = true,
                    RoleId = role != null ? role.Id : Guid.Empty,
                    Role = role
                };
                await db.Users.AddAsync(user);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting seed user: {ex.Message}");
                }
            }
            else
            {
                return;
            }
        }

        public async Task<User> RegistByGmail(GoogleJsonWebSignature.Payload signedParameter)
        {
            User? user = await db.Users.FirstOrDefaultAsync(u => u.Email == signedParameter.Email);
            if (user == null)
            {
                Role? adminRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
                if (adminRole == null)
                {
                    throw new InvalidOperationException("Role 'Admin' belum ada. Jalankan InsertSeedRole terlebih dahulu.");
                }

                user = new User
                {
                    Username = signedParameter.Name,
                    Email = signedParameter.Email,
                    CreateAt = DateTime.UtcNow,
                    IsSystemMaster = false,
                    RoleId = adminRole.Id
                };
                await db.Users.AddAsync(user);
                await db.SaveChangesAsync();
            }
            return user;

        }
    }
   

    }
