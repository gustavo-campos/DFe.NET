/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/

using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace NFCom.Testes.Comum;

/// <summary>
/// Certificado digital autoassinado (RSA-2048) criado em tempo de execução para os testes de assinatura.
/// </summary>
/// <remarks>
/// Nenhum certificado real nem senha fica no repositório: o par de chaves é gerado a cada execução e
/// reimportado com <see cref="X509KeyStorageFlags.Exportable"/> para que a chave privada possa ser usada
/// pelo <see cref="SignedXml"/> e pela assinatura PKCS#1 do QR Code.
/// </remarks>
internal static class CertificadoTeste
{
    private static readonly Lazy<X509Certificate2> Instancia = new Lazy<X509Certificate2>(Criar);

    /// <summary>Certificado com chave privada, compartilhado pelos testes.</summary>
    public static X509Certificate2 Certificado => Instancia.Value;

    /// <summary>
    /// Verifica a primeira assinatura XMLDSig encontrada no XML com a chave pública do certificado de teste.
    /// </summary>
    /// <param name="xml">XML que contém o elemento ds:Signature.</param>
    /// <returns>Verdadeiro quando a assinatura confere.</returns>
    public static bool AssinaturaConfere(string xml)
    {
        var documento = new XmlDocument { PreserveWhitespace = true };
        documento.LoadXml(xml);

        var assinaturas = documento.GetElementsByTagName("Signature", SignedXml.XmlDsigNamespaceUrl);
        if (assinaturas.Count == 0)
            return false;

        var assinado = new SignedXml(documento);
        assinado.LoadXml((XmlElement)assinaturas[0]!);
        return assinado.CheckSignature(Certificado, true);
    }

    private static X509Certificate2 Criar()
    {
        using var rsa = RSA.Create(2048);
        var requisicao = new CertificateRequest("CN=NFCom Testes Autoassinado, O=DFe.NET Testes", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var temporario = requisicao.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(1));
        var pfx = temporario.Export(X509ContentType.Pfx);
        return new X509Certificate2(pfx, (string?)null, X509KeyStorageFlags.Exportable | X509KeyStorageFlags.EphemeralKeySet);
    }
}
