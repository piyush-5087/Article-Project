

using System.ComponentModel.DataAnnotations;

namespace EmailService.Contracts;

public class EmailOptions
{
    [Required]
    public string EmailServiceProvider { get; init; } = null!;
    [Required]
    public string EmailFromAddress {  get; init; } = null!;
    [Required]
    public Smtp Smtp { get; init; } = null!;

}


public class Smtp
{
    [Required]
    public string Host { get; init; }
    [Required]
    public int Port { get; init; }
    [Required]
    public string Username {  get; init; }
    [Required]
    public string Password { get; init; }
    public string DeliveryMethod {  get; init; }
    public string PickupDirectoryLocation { get; init; }
    public bool UseSSL { get; init; } = true;
}