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
using DFe.Classes.Entidades;
using DFe.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NF3e.Classes.Flags;
using NF3e.Testes.Comum;
using NF3e.Utils.Enderecos;
using NF3e.Utils.Extensoes;
using NF3eDocumento = NF3e.Classes.NF3e;

namespace NF3e.Testes.Utils.Extensoes;

/// <summary>
/// Testes de <see cref="ExtNF3e"/>: chave de acesso (Id e cDV), assinatura XMLDSig verificável após a
/// serialização, QR Code normal e em contingência, serialização de ida e volta e validade da NF3e completa no XSD.
/// </summary>
[TestClass]
public class ExtNF3eTestes
{
    private const string UrlQrCodeSvrs = "https://dfe-portal.svrs.rs.gov.br/nf3e/qrCode";

    [TestMethod("Dada uma NF3e com ide e emit, quando gerada a chave, então preenche Id com NF3e + 44 posições e o cDV")]
    public void DadaNF3eQuandoGeradaChaveEntaoPreencheIdECdv()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();

        // Act
        var chave = nf3e.GerarChave();

        // Assert
        Assert.AreEqual(44, chave.Length);
        Assert.AreEqual("NF3e" + chave, nf3e.infNF3e.Id);
        Assert.AreEqual(chave, nf3e.ObterChave());
        Assert.AreEqual(int.Parse(chave.Substring(43, 1)), nf3e.infNF3e.ide.cDV);
        Assert.AreEqual("43" + "2612" + NF3eDadosTeste.CnpjEmitente + "66" + "001" + "000000001" + "1" + "0" + "1000000", chave.Substring(0, 43));
        Assert.IsTrue(ChaveFiscal.ChaveValida(chave));
    }

    [TestMethod("Dada uma NF3e com cNF inválido, quando gerada a chave, então lança InvalidOperationException")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("123456")]
    [DataRow("12345678")]
    [DataRow("12A4567")]
    [DataRow("-123456")]
    public void DadaNF3eComCnfInvalidoQuandoGeradaChaveEntaoLancaExcecao(string? cNF)
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();
        nf3e.infNF3e.ide.cNF = cNF!;

        // Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => nf3e.GerarChave());

        // Assert
        StringAssert.Contains(excecao.Message, "cNF");
        Assert.IsNull(nf3e.infNF3e.Id);
    }

    [TestMethod("Dada uma NF3e sem emit, quando gerada a chave, então lança InvalidOperationException")]
    public void DadaNF3eSemEmitQuandoGeradaChaveEntaoLancaExcecao()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();
        nf3e.infNF3e.emit = null;

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => nf3e.GerarChave());
    }

    [TestMethod("Dada uma NF3e sem Id, quando obtida a chave, então devolve null")]
    public void DadaNF3eSemIdQuandoObtidaChaveEntaoDevolveNull()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();

        // Act
        var chave = nf3e.ObterChave();

        // Assert
        Assert.IsNull(chave);
    }

    [TestMethod("Dada uma NF3e com chave, quando assinada e serializada, então a assinatura confere com SignedXml.CheckSignature")]
    public void DadaNF3eComChaveQuandoAssinadaEntaoAssinaturaConfere()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();
        nf3e.GerarChave();
        nf3e.AdicionarQrCode(UrlQrCodeSvrs, null!);

        // Act
        nf3e.Assinar(CertificadoTeste.Certificado);
        var xml = nf3e.ObterXmlString();

        // Assert
        Assert.IsNotNull(nf3e.Signature);
        StringAssert.Contains(xml, "<Reference URI=\"#" + nf3e.infNF3e.Id + "\">");
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
    }

    [TestMethod("Dada uma NF3e assinada, quando alterado um valor depois da assinatura, então a assinatura não confere")]
    public void DadaNF3eAssinadaQuandoAlteradaEntaoAssinaturaNaoConfere()
    {
        // Arrange
        var xml = NF3eDadosTeste.Preparar(NF3eDadosTeste.Base()).ObterXmlString();

        // Act
        var adulterado = xml.Replace("<xNome>CLIENTE TESTE</xNome>", "<xNome>OUTRO CLIENTE</xNome>");

        // Assert
        Assert.AreNotEqual(xml, adulterado);
        Assert.IsFalse(CertificadoTeste.AssinaturaConfere(adulterado));
    }

    [TestMethod("Dada uma NF3e já assinada, quando assinada de novo, então substitui a assinatura e continua verificável")]
    public void DadaNF3eJaAssinadaQuandoAssinadaDeNovoEntaoContinuaVerificavel()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Preparar(NF3eDadosTeste.Base());
        nf3e.infNF3e.ide.verProc = "Teste 2.0";

        // Act
        nf3e.Assinar(CertificadoTeste.Certificado);
        var xml = nf3e.ObterXmlString();

        // Assert
        Assert.AreEqual(1, xml.Split("<Signature ").Length - 1);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
    }

    [TestMethod("Dada uma NF3e sem Id, quando assinada, então lança InvalidOperationException")]
    public void DadaNF3eSemIdQuandoAssinadaEntaoLancaExcecao()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => nf3e.Assinar(CertificadoTeste.Certificado));
    }

    [TestMethod("Dada uma NF3e com Id, quando assinada sem certificado, então lança ArgumentNullException")]
    public void DadaNF3eQuandoAssinadaSemCertificadoEntaoLancaArgumentNull()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();
        nf3e.GerarChave();

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => nf3e.Assinar(null!));
    }

    [TestMethod("Dada uma NF3e em emissão normal, quando adicionado o QR Code, então preenche qrCodNF3e sem sign")]
    public void DadaEmissaoNormalQuandoAdicionadoQrCodeEntaoSemSign()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();
        var chave = nf3e.GerarChave();

        // Act
        var qrCode = nf3e.AdicionarQrCode(UrlQrCodeSvrs, null!);

        // Assert
        Assert.AreEqual(UrlQrCodeSvrs + "?chNF3e=" + chave + "&tpAmb=2", qrCode);
        Assert.AreEqual(qrCode, nf3e.infNF3eSupl.qrCodNF3e);
    }

    [TestMethod("Dada uma NF3e em contingência, quando adicionado o QR Code, então inclui sign verificável com a chave pública")]
    public void DadaContingenciaQuandoAdicionadoQrCodeEntaoIncluiSignVerificavel()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();
        nf3e.infNF3e.ide.tpEmis = TipoEmissaoNF3e.ContingenciaOffLine;
        var chave = nf3e.GerarChave();

        // Act
        var qrCode = nf3e.AdicionarQrCode(UrlQrCodeSvrs, CertificadoTeste.Certificado);

        // Assert
        Assert.AreEqual("2", chave.Substring(34, 1), "tpEmis na chave");
        var indice = qrCode.IndexOf("&sign=", StringComparison.Ordinal);
        Assert.IsTrue(indice > 0, qrCode);
        var assinatura = Convert.FromBase64String(qrCode.Substring(indice + "&sign=".Length));
        using var rsa = CertificadoTeste.Certificado.GetRSAPublicKey()!;
        Assert.IsTrue(rsa.VerifyData(Encoding.UTF8.GetBytes(chave), assinatura, HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1));
    }

    [TestMethod("Dada uma NF3e em contingência, quando adicionado o QR Code sem certificado, então lança ArgumentNullException")]
    public void DadaContingenciaQuandoAdicionadoQrCodeSemCertificadoEntaoLanca()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();
        nf3e.infNF3e.ide.tpEmis = TipoEmissaoNF3e.ContingenciaOffLine;
        nf3e.GerarChave();

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => nf3e.AdicionarQrCode(UrlQrCodeSvrs, null!));
    }

    [TestMethod("Dada uma NF3e sem chave, quando adicionado o QR Code, então lança InvalidOperationException")]
    public void DadaNF3eSemChaveQuandoAdicionadoQrCodeEntaoLanca()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => nf3e.AdicionarQrCode(UrlQrCodeSvrs, CertificadoTeste.Certificado));
    }

    [TestMethod("Dada uma NF3e completa assinada, quando serializada e lida de volta, então o XML é idêntico e a assinatura confere")]
    public void DadaNF3eCompletaQuandoSerializadaELidaEntaoXmlIdentico()
    {
        // Arrange
        var xml = NF3eDadosTeste.Preparar(NF3eDadosTeste.Completa()).ObterXmlString();

        // Act
        var lida = ExtNF3e.CarregarDeXmlString(xml);
        var xmlNovamente = lida.ObterXmlString();

        // Assert
        Assert.AreEqual(xml, xmlNovamente);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xmlNovamente));
        Assert.AreEqual(2, lida.infNF3e.NFdet.Count);
        Assert.AreEqual(9, lida.infNF3e.NFdet[1].det.Count);
        Assert.AreEqual(0.6375m, lida.infNF3e.NFdet[0].det[0].detItem.prod.vItemLiq);
        Assert.AreEqual(2, lida.infNF3e.gSCEE.gConsumidor[0].EnergiaAlocada.Count);
        Assert.AreEqual(50m, lida.infNF3e.gSCEE.gConsumidor[0].EnergiaInjetada[0].Energia);
    }

    [TestMethod("Dada uma NF3e completa com IBS/CBS, gSub e contingência, quando assinada e serializada, então é válida no XSD")]
    public void DadaNF3eCompletaQuandoAssinadaEntaoValidaNoXsd()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Completa();

        // Act
        var xml = NF3eDadosTeste.Preparar(nf3e).ObterXmlString();

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
        StringAssert.Contains(xml, "<IBSCBS>");
        StringAssert.Contains(xml, "<gSub>");
        StringAssert.Contains(xml, "&amp;sign=");
    }

    [TestMethod("Dadas NF3es de cada autorizador, quando preparadas com o QR Code da UF, então são válidas no XSD")]
    [DataRow(Estado.MG, "3106200")]
    [DataRow(Estado.MS, "5002704")]
    [DataRow(Estado.MT, "5103403")]
    [DataRow(Estado.PR, "4106902")]
    [DataRow(Estado.SC, "4205407")]
    [DataRow(Estado.SP, "3550308")]
    public void DadasNF3esDeCadaAutorizadorQuandoPreparadasEntaoValidasNoXsd(Estado uf, string cMun)
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();
        nf3e.infNF3e.ide.cUF = uf;
        nf3e.infNF3e.ide.cMunFG = cMun;
        nf3e.infNF3e.emit.enderEmit.UF = uf;
        nf3e.infNF3e.emit.enderEmit.cMun = cMun;

        // Act
        var xml = NF3eDadosTeste.Preparar(nf3e).ObterXmlString();

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        StringAssert.StartsWith(nf3e.infNF3eSupl.qrCodNF3e, EnderecadorNF3e.ObterUrls(uf, nf3e.infNF3e.ide.tpAmb).QrCode + "?chNF3e=");
    }

    [TestMethod("Dado um XML vazio, quando carregada a NF3e, então lança ArgumentException")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("  ")]
    public void DadoXmlVazioQuandoCarregadaEntaoLancaArgumentException(string? xml)
    {
        // Arrange / Act / Assert
        Assert.ThrowsException<ArgumentException>(() => ExtNF3e.CarregarDeXmlString(xml!));
    }

    [TestMethod("Dada uma NF3e nula, quando serializada, então lança ArgumentNullException")]
    public void DadaNF3eNulaQuandoSerializadaEntaoLancaArgumentNull()
    {
        // Arrange
        NF3eDocumento? nf3e = null;

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => nf3e!.ObterXmlString());
    }
}
