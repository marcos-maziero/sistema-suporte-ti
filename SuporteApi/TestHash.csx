using System;
using System.Security.Cryptography;
using System.Text;

var senha = "Teste@123";
using var sha256 = SHA256.Create();
var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(senha));
var hash = Convert.ToBase64String(bytes);
Console.WriteLine($"Senha: {senha}");
Console.WriteLine($"Hash: {hash}");
