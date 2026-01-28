namespace ApiEmpresa.DTOs;

public class EmpresaDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Ruc { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
}

public class EmpresaResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ruc { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
}
