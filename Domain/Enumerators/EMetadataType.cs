namespace Domain.Enumerators;

public enum EMetadataType : byte
{
  /// <summary>
  /// O metadado associado a este tipo é um número de telefone.
  /// </summary>
  Telephone = 1,

  /// <summary>
  /// O metadado associado a este tipo é um endereço de e-mail.
  /// </summary>
  Email = 2
}
