namespace progrClase4.Patrones.Adapter;

/// <summary>
/// Target del patrón Adapter: la única interfaz que conoce nuestro sistema.
/// Trabaja en bolivianos y devuelve verdadero/falso.
/// </summary>
public interface IPasarelaPago
{
    bool Cobrar(decimal montoBs, string referencia);
}
