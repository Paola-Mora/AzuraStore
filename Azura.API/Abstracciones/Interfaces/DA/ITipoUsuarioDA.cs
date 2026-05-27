namespace Abstracciones.Interfaces.DA
{
    public interface ITipoUsuarioDA
    {
        Task<IEnumerable<TipoUsuarioResponse>> Obtener();
    }
}
