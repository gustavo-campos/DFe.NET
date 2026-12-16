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
using System.Text;
using DFe.Classes.Flags;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFCom.Testes.Comum;
using NFCom.Utils.QrCode;

namespace NFCom.Testes.Utils.QrCode;

/// <summary>
/// Testes de <see cref="QrCodeNFCom"/>: formato da emissão normal e da contingência off-line (parâmetro sign com
/// RSA-SHA1 sobre a chave, MOC VG §9.2) e validação das entradas.
/// </summary>
[TestClass]
public class QrCodeNFComTestes
{
    private const string Url = "https://dfe-portal.svrs.rs.gov.br/nfcom/qrCode";
    private const string Chave = "43261212345678000190620010000000011000000010";

    [TestMethod("Dada uma NFCom em emissão normal, quando montado o QR Code, então segue URL?chNFCom=chave&tpAmb=ambiente")]
    [DataRow(TipoAmbiente.Producao, "1")]
    [DataRow(TipoAmbiente.Homologacao, "2")]
    public void DadaEmissaoNormalQuandoMontadoEntaoSegueFormatoDoMoc(TipoAmbiente ambiente, string tpAmb)
    {
        // Arrange / Act
        var qrCode = QrCodeNFCom.Montar(Url, Chave, ambiente);

        // Assert
        Assert.AreEqual(Url + "?chNFCom=" + Chave + "&tpAmb=" + tpAmb, qrCode);
    }

    [TestMethod("Dada uma URL terminada em interrogação, quando montado o QR Code, então não duplica o separador")]
    public void DadaUrlTerminadaEmInterrogacaoQuandoMontadoEntaoNaoDuplica()
    {
        // Arrange / Act
        var qrCode = QrCodeNFCom.Montar(Url + "?", Chave, TipoAmbiente.Homologacao);

        // Assert
        Assert.AreEqual(Url + "?chNFCom=" + Chave + "&tpAmb=2", qrCode);
    }

    [TestMethod("Dada uma NFCom em contingência, quando montado o QR Code, então o sign confere com a chave pública do certificado")]
    public void DadaContingenciaQuandoMontadoEntaoSignConfereComChavePublica()
    {
        // Arrange
        var certificado = CertificadoTeste.Certificado;

        // Act
        var qrCode = QrCodeNFCom.MontarContingencia(Url, Chave, TipoAmbiente.Homologacao, certificado);

        // Assert
        var prefixo = Url + "?chNFCom=" + Chave + "&tpAmb=2&sign=";
        Assert.IsTrue(qrCode.StartsWith(prefixo, StringComparison.Ordinal), qrCode);
        var assinatura = Convert.FromBase64String(qrCode.Substring(prefixo.Length));
        using var rsa = certificado.GetRSAPublicKey()!;
        Assert.IsTrue(rsa.VerifyData(Encoding.UTF8.GetBytes(Chave), assinatura, HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1));
        Assert.IsFalse(rsa.VerifyData(Encoding.UTF8.GetBytes(Chave.Substring(0, 43) + "9"), assinatura, HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1));
    }

    [TestMethod("Dada uma URL vazia, quando montado o QR Code, então lança ArgumentException")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void DadaUrlVaziaQuandoMontadoEntaoLancaArgumentException(string? url)
    {
        // Arrange / Act
        var excecao = Assert.ThrowsException<ArgumentException>(() => QrCodeNFCom.Montar(url!, Chave, TipoAmbiente.Homologacao));

        // Assert
        Assert.AreEqual("urlQrCode", excecao.ParamName);
    }

    [TestMethod("Dada uma chave sem 44 caracteres, quando montado o QR Code, então lança ArgumentException")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("4326121234567800019062001000000001100000001")]
    [DataRow("432612123456780001906200100000000110000000100")]
    public void DadaChaveInvalidaQuandoMontadoEntaoLancaArgumentException(string? chave)
    {
        // Arrange / Act
        var excecao = Assert.ThrowsException<ArgumentException>(() => QrCodeNFCom.Montar(Url, chave!, TipoAmbiente.Homologacao));

        // Assert
        Assert.AreEqual("chave", excecao.ParamName);
    }

    [TestMethod("Dada a contingência sem certificado, quando montado o QR Code, então lança ArgumentNullException")]
    public void DadaContingenciaSemCertificadoQuandoMontadoEntaoLancaArgumentNull()
    {
        // Arrange / Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => QrCodeNFCom.MontarContingencia(Url, Chave, TipoAmbiente.Homologacao, null!));
    }

    [TestMethod("Dada a contingência com chave inválida, quando montado o QR Code, então lança ArgumentException")]
    public void DadaContingenciaComChaveInvalidaQuandoMontadoEntaoLancaArgumentException()
    {
        // Arrange / Act / Assert
        Assert.ThrowsException<ArgumentException>(() => QrCodeNFCom.MontarContingencia(Url, "123", TipoAmbiente.Homologacao, CertificadoTeste.Certificado));
    }
}
