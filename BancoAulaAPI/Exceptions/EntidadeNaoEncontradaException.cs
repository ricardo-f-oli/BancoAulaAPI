public class EntidadeNaoEncontradaException : KeyNotFoundException
{
    public EntidadeNaoEncontradaException(string entidade, object id) : 
    base($"A entidade '{entidade}' com o identificador '{id}' não foi encontrada."){}
}