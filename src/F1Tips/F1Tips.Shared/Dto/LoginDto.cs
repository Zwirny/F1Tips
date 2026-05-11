using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace F1Tips.Shared.Dto;

public class LoginDto
{
    [Required(ErrorMessage = "Username ist erforderlich")]
    public string Username { get; set; }
    [Required(ErrorMessage = "Passwort ist erforderlich")]
    public string Password { get; set; }
}
