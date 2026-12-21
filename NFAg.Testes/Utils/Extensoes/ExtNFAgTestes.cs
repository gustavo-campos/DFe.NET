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
using NFAg.Classes.Flags;
using NFAg.Testes.Comum;
using NFAg.Utils.Enderecos;
using NFAg.Utils.Extensoes;
using NFAgDocumento = NFAg.Classes.NFAg;

namespace NFAg.Testes.Utils.Extensoes;

/// <summary>
/// Testes de <see cref="ExtNFAg"/>: chave de acesso (Id e cDV), assinatura XMLDSig verificável após a
/// serialização, QR Code normal e em contingência, serialização de ida e volta e validade da NFAg completa no XSD.
/// </summary>
[TestClass]
public class ExtNFAgTestes
{
    private const string UrlQrCodeSvrs = "https://dfe-portal.svrs.rs.gov.br/nfag/qrCode";

    [TestMethod("Dada uma NFAg com ide e emit, quando gerada a chave, então preenche Id com NFAG + 44 posições (pattern do XSD) e o cDV")]
    public void DadaNFAgQuandoGeradaChaveEntaoPreencheIdECdv()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();

        // Act
        var chave = nfag.GerarChave();

        // Assert
        Assert.AreEqual(44, chave.Length);
        Assert.AreEqual("NFAG" + chave, nfag.infNFAg.Id);
        Assert.IsTrue(System.Text.RegularExpressions.Regex.IsMatch(nfag.infNFAg.Id, "^NFAG[0-9]{6}[A-Z0-9]{12}[0-9]{26}$"));
        Assert.AreEqual(chave, nfag.ObterChave());
        Assert.AreEqual(int.Parse(chave.Substring(43, 1)), nfag.infNFAg.ide.cDV);
        Assert.AreEqual("43" + "2612" + NFAgDadosTeste.CnpjEmitente + "75" + "001" + "000000001" + "1" + "0" + "1000000", chave.Substring(0, 43));
        Assert.IsTrue(ChaveFiscal.ChaveValida(chave));
    }

    [TestMethod("Dada uma NFAg com cNF inválido, quando gerada a chave, então lança InvalidOperationException")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("123456")]
    [DataRow("12345678")]
    [DataRow("12A4567")]
    [DataRow("-123456")]
    public void DadaNFAgComCnfInvalidoQuandoGeradaChaveEntaoLancaExcecao(string? cNF)
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        nfag.infNFAg.ide.cNF = cNF!;

        // Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => nfag.GerarChave());

        // Assert
        StringAssert.Contains(excecao.Message, "cNF");
        Assert.IsNull(nfag.infNFAg.Id);
    }

    [TestMethod("Dada uma NFAg sem emit, quando gerada a chave, então lança InvalidOperationException")]
    public void DadaNFAgSemEmitQuandoGeradaChaveEntaoLancaExcecao()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        nfag.infNFAg.emit = null;

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => nfag.GerarChave());
    }

    [TestMethod("Dada uma NFAg sem Id, quando obtida a chave, então devolve null")]
    public void DadaNFAgSemIdQuandoObtidaChaveEntaoDevolveNull()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();

        // Act
        var chave = nfag.ObterChave();

        // Assert
        Assert.IsNull(chave);
    }

    [TestMethod("Dada uma NFAg com chave, quando assinada e serializada, então a assinatura confere com SignedXml.CheckSignature")]
    public void DadaNFAgComChaveQuandoAssinadaEntaoAssinaturaConfere()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        nfag.GerarChave();
        nfag.AdicionarQrCode(UrlQrCodeSvrs, null!);

        // Act
        nfag.Assinar(CertificadoTeste.Certificado);
        var xml = nfag.ObterXmlString();

        // Assert
        Assert.IsNotNull(nfag.Signature);
        StringAssert.Contains(xml, "<Reference URI=\"#" + nfag.infNFAg.Id + "\">");
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
    }

    [TestMethod("Dada uma NFAg assinada, quando alterado um valor depois da assinatura, então a assinatura não confere")]
    public void DadaNFAgAssinadaQuandoAlteradaEntaoAssinaturaNaoConfere()
    {
        // Arrange
        var xml = NFAgDadosTeste.Preparar(NFAgDadosTeste.Base()).ObterXmlString();

        // Act
        var adulterado = xml.Replace("<xNome>CLIENTE TESTE</xNome>", "<xNome>OUTRO CLIENTE</xNome>");

        // Assert
        Assert.AreNotEqual(xml, adulterado);
        Assert.IsFalse(CertificadoTeste.AssinaturaConfere(adulterado));
    }

    [TestMethod("Dada uma NFAg já assinada, quando assinada de novo, então substitui a assinatura e continua verificável")]
    public void DadaNFAgJaAssinadaQuandoAssinadaDeNovoEntaoContinuaVerificavel()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Preparar(NFAgDadosTeste.Base());
        nfag.infNFAg.ide.verProc = "Teste 2.0";

        // Act
        nfag.Assinar(CertificadoTeste.Certificado);
        var xml = nfag.ObterXmlString();

        // Assert
        Assert.AreEqual(1, xml.Split("<Signature ").Length - 1);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
    }

    [TestMethod("Dada uma NFAg sem Id, quando assinada, então lança InvalidOperationException")]
    public void DadaNFAgSemIdQuandoAssinadaEntaoLancaExcecao()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => nfag.Assinar(CertificadoTeste.Certificado));
    }

    [TestMethod("Dada uma NFAg com Id, quando assinada sem certificado, então lança ArgumentNullException")]
    public void DadaNFAgQuandoAssinadaSemCertificadoEntaoLancaArgumentNull()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        nfag.GerarChave();

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => nfag.Assinar(null!));
    }

    [TestMethod("Dada uma NFAg em emissão normal, quando adicionado o QR Code, então preenche qrCodNFAg sem sign")]
    public void DadaEmissaoNormalQuandoAdicionadoQrCodeEntaoSemSign()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        var chave = nfag.GerarChave();

        // Act
        var qrCode = nfag.AdicionarQrCode(UrlQrCodeSvrs, null!);

        // Assert
        Assert.AreEqual(UrlQrCodeSvrs + "?chNFAg=" + chave + "&tpAmb=2", qrCode);
        Assert.AreEqual(qrCode, nfag.infNFAgSupl.qrCodNFAg);
    }

    [TestMethod("Dada uma NFAg em contingência, quando adicionado o QR Code, então inclui sign verificável com a chave pública")]
    public void DadaContingenciaQuandoAdicionadoQrCodeEntaoIncluiSignVerificavel()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        nfag.infNFAg.ide.tpEmis = TipoEmissaoNFAg.ContingenciaOffLine;
        var chave = nfag.GerarChave();

        // Act
        var qrCode = nfag.AdicionarQrCode(UrlQrCodeSvrs, CertificadoTeste.Certificado);

        // Assert
        Assert.AreEqual("2", chave.Substring(34, 1), "tpEmis na chave");
        var indice = qrCode.IndexOf("&sign=", StringComparison.Ordinal);
        Assert.IsTrue(indice > 0, qrCode);
        var assinatura = Convert.FromBase64String(qrCode.Substring(indice + "&sign=".Length));
        using var rsa = CertificadoTeste.Certificado.GetRSAPublicKey()!;
        Assert.IsTrue(rsa.VerifyData(Encoding.UTF8.GetBytes(chave), assinatura, HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1));
    }

    [TestMethod("Dada uma NFAg em contingência, quando adicionado o QR Code sem certificado, então lança ArgumentNullException")]
    public void DadaContingenciaQuandoAdicionadoQrCodeSemCertificadoEntaoLanca()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        nfag.infNFAg.ide.tpEmis = TipoEmissaoNFAg.ContingenciaOffLine;
        nfag.GerarChave();

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => nfag.AdicionarQrCode(UrlQrCodeSvrs, null!));
    }

    [TestMethod("Dada uma NFAg sem chave, quando adicionado o QR Code, então lança InvalidOperationException")]
    public void DadaNFAgSemChaveQuandoAdicionadoQrCodeEntaoLanca()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => nfag.AdicionarQrCode(UrlQrCodeSvrs, CertificadoTeste.Certificado));
    }

    [TestMethod("Dada uma NFAg completa assinada, quando serializada e lida de volta, então o XML é idêntico e a assinatura confere")]
    public void DadaNFAgCompletaQuandoSerializadaELidaEntaoXmlIdentico()
    {
        // Arrange
        var xml = NFAgDadosTeste.Preparar(NFAgDadosTeste.Completa()).ObterXmlString();

        // Act
        var lida = ExtNFAg.CarregarDeXmlString(xml);
        var xmlNovamente = lida.ObterXmlString();

        // Assert
        Assert.AreEqual(xml, xmlNovamente);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xmlNovamente));
        Assert.AreEqual(2, lida.infNFAg.det.Count);
        Assert.AreEqual(5.1234m, lida.infNFAg.det[0].prod.vItemLiq);
        Assert.AreEqual(51.234m, lida.infNFAg.det[0].prod.vProdLiq);
        Assert.AreEqual(2, lida.infNFAg.gMed.Count);
        Assert.AreEqual("HID001", lida.infNFAg.gMed[0].idMedidor);
        Assert.AreEqual(TipoFaturamentoNFAg.Conjunto, lida.infNFAg.ide.tpFat);
        Assert.AreEqual(NFAgDadosTeste.ChaveReferenciada, lida.infNFAg.gFatConjunto.chNFAgFat);
    }

    [TestMethod("Dada uma NFAg completa com IBS/CBS, gSub, gAgencia, gQualiAgua e contingência, quando assinada e serializada, então é válida no XSD")]
    public void DadaNFAgCompletaQuandoAssinadaEntaoValidaNoXsd()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Completa();

        // Act
        var xml = NFAgDadosTeste.Preparar(nfag).ObterXmlString();

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
        StringAssert.Contains(xml, "<IBSCBS>");
        StringAssert.Contains(xml, "<gSub>");
        StringAssert.Contains(xml, "<gAgencia>");
        StringAssert.Contains(xml, "<gQualiAgua>");
        StringAssert.Contains(xml, "<ligacao>");
        StringAssert.Contains(xml, "<gPIX>");
        StringAssert.Contains(xml, "&amp;sign=");
    }

    [TestMethod("Dadas NFAgs de várias UFs, quando preparadas com o QR Code da SVRS, então são válidas no XSD")]
    [DataRow(Estado.MG, "3106200")]
    [DataRow(Estado.PR, "4106902")]
    [DataRow(Estado.SC, "4205407")]
    [DataRow(Estado.SP, "3550308")]
    public void DadasNFAgsDeVariasUfsQuandoPreparadasEntaoValidasNoXsd(Estado uf, string cMun)
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        nfag.infNFAg.ide.cUF = uf;
        nfag.infNFAg.ide.cMunFG = cMun;
        nfag.infNFAg.emit.enderEmit.UF = uf;
        nfag.infNFAg.emit.enderEmit.cMun = cMun;

        // Act
        var xml = NFAgDadosTeste.Preparar(nfag).ObterXmlString();

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        StringAssert.StartsWith(nfag.infNFAgSupl.qrCodNFAg, EnderecadorNFAg.ObterUrls(uf, nfag.infNFAg.ide.tpAmb).QrCode + "?chNFAg=");
    }

    [TestMethod("Dado um XML vazio, quando carregada a NFAg, então lança ArgumentException")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("  ")]
    public void DadoXmlVazioQuandoCarregadaEntaoLancaArgumentException(string? xml)
    {
        // Arrange / Act / Assert
        Assert.ThrowsException<ArgumentException>(() => ExtNFAg.CarregarDeXmlString(xml!));
    }

    [TestMethod("Dada uma NFAg nula, quando serializada, então lança ArgumentNullException")]
    public void DadaNFAgNulaQuandoSerializadaEntaoLancaArgumentNull()
    {
        // Arrange
        NFAgDocumento? nfag = null;

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => nfag!.ObterXmlString());
    }
}
