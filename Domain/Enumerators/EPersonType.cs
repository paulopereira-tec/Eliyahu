namespace Domain.Enumerators;

public enum EPersonType : byte
{
  /// <summary>
  /// Indica que se trata de um usuário, funcionário da empresa contratante do sistema.
  /// </summary>
  User = 1,

  /// <summary>
  /// Indica que se trata de um cliente ou fornecedor, ou seja, uma pessoa que tem relação comercial com a empresa contratante do sistema.
  /// </summary>
  Customer = 2,

  /// <summary>
  /// Indica que se trata de um fornecedor, ou seja, uma pessoa ou empresa que fornece produtos ou serviços para a empresa contratante do sistema.
  /// </summary>
  Supplier = 3
}
