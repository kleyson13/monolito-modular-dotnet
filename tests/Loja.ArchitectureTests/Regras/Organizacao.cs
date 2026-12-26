namespace Loja.ArchitectureTests.Regras;

internal static class Organizacao
{
    public static IReadOnlyList<string> FindHandlersForaDoPadrao(Alvo alvo) =>
        alvo.GetTypes(alvo.Application, "Application")
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.Name.EndsWith("CommandHandler", StringComparison.Ordinal))
            .Where(type => type.IsPublic || !type.IsSealed || !HasComandoAoLado(type))
            .Select(type => type.Name)
            .ToList();

    public static IReadOnlyList<string> FindTiposNaRaizDoContexto(Alvo alvo) =>
        Alvo.Contextos
            .Select(contexto => $"Application.{contexto}")
            .SelectMany(raiz => alvo.GetTypes(alvo.Application, raiz).Where(type => type.Namespace == $"{alvo.Raiz}.{raiz}"))
            .Select(type => type.Name)
            .ToList();

    public static IReadOnlyList<string> FindRepositoriosForaDaPasta(Alvo alvo) =>
        FindForaDaPasta(alvo, "Repository", ".Repositories");

    public static IReadOnlyList<string> FindConfiguracoesForaDaPasta(Alvo alvo) =>
        FindForaDaPasta(alvo, "Configuration", ".Persistence");

    public static IReadOnlyList<string> FindContextosSemModulo(Alvo alvo) =>
        Alvo.Contextos
            .Where(contexto =>
            {
                var tipos = alvo.GetTypes(alvo.Infrastructure, $"Infrastructure.{contexto}");
                return tipos.Any(type => type.Name.EndsWith("Repository", StringComparison.Ordinal))
                    && tipos.All(type => type.Name != $"{contexto}Module");
            })
            .ToList();

    private static bool HasComandoAoLado(Type handler) =>
        handler.Assembly.GetType($"{handler.Namespace}.{handler.Name[..^"Handler".Length]}") is not null;

    private static List<string> FindForaDaPasta(Alvo alvo, string sufixo, string pasta) =>
        alvo.GetTypes(alvo.Infrastructure, "Infrastructure")
            .Where(type => type.Name.EndsWith(sufixo, StringComparison.Ordinal) && !type.Namespace!.EndsWith(pasta, StringComparison.Ordinal))
            .Select(type => type.Name)
            .ToList();
}
