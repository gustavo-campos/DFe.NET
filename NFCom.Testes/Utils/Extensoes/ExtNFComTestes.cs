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
using NFCom.Classes.Flags;
using NFCom.Testes.Comum;
using NFCom.Utils.Enderecos;
using NFCom.Utils.Extensoes;
using NFComDocumento = NFCom.Classes.NFCom;

namespace NFCom.Testes.Utils.Extensoes;

/// <summary>
/// Testes de <see cref="ExtNFCom"/>: chave de acesso (Id e cDV), assinatura XMLDSig verificável após a
/// serialização, QR Code normal e em contingência, serialização de ida e volta e validade da NFCom completa no XSD.
/// </summary>
[TestClass]
public class ExtNFComTestes
{
    private const string UrlQrCodeSvrs = "https://dfe-portal.svrs.rs.gov.br/nfcom/qrCode";

    [TestMethod("Dada uma NFCom com ide e emit, quando gerada a chave, então preenche Id com NFCom + 44 posições e o cDV")]
    public void DadaNFComQuandoGeradaChaveEntaoPreencheIdECdv()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();

        // Act
        var chave = nfcom.GerarChave();

        // Assert
        Assert.AreEqual(44, chave.Length);
        Assert.AreEqual("NFCom" + chave, nfcom.infNFCom.Id);
        Assert.AreEqual(chave, nfcom.ObterChave());
        Assert.AreEqual(int.Parse(chave.Substring(43, 1)), nfcom.infNFCom.ide.cDV);
        Assert.AreEqual("43" + "2612" + NFComDadosTeste.CnpjEmitente + "62" + "001" + "000000001" + "1" + "0" + "1000000", chave.Substring(0, 43));
        Assert.IsTrue(ChaveFiscal.ChaveValida(chave));
    }

    [TestMethod("Dada uma NFCom com cNF inválido, quando gerada a chave, então lança InvalidOperationException")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("123456")]
    [DataRow("12345678")]
    [DataRow("12A4567")]
    [DataRow("-123456")]
    public void DadaNFComComCnfInvalidoQuandoGeradaChaveEntaoLancaExcecao(string? cNF)
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();
        nfcom.infNFCom.ide.cNF = cNF!;

        // Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => nfcom.GerarChave());

        // Assert
        StringAssert.Contains(excecao.Message, "cNF");
        Assert.IsNull(nfcom.infNFCom.Id);
    }

    [TestMethod("Dada uma NFCom sem emit, quando gerada a chave, então lança InvalidOperationException")]
    public void DadaNFComSemEmitQuandoGeradaChaveEntaoLancaExcecao()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();
        nfcom.infNFCom.emit = null;

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => nfcom.GerarChave());
    }

    [TestMethod("Dada uma NFCom sem Id, quando obtida a chave, então devolve null")]
    public void DadaNFComSemIdQuandoObtidaChaveEntaoDevolveNull()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();

        // Act
        var chave = nfcom.ObterChave();

        // Assert
        Assert.IsNull(chave);
    }

    [TestMethod("Dada uma NFCom com chave, quando assinada e serializada, então a assinatura confere com SignedXml.CheckSignature")]
    public void DadaNFComComChaveQuandoAssinadaEntaoAssinaturaConfere()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();
        nfcom.GerarChave();
        nfcom.AdicionarQrCode(UrlQrCodeSvrs, null!);

        // Act
        nfcom.Assinar(CertificadoTeste.Certificado);
        var xml = nfcom.ObterXmlString();

        // Assert
        Assert.IsNotNull(nfcom.Signature);
        StringAssert.Contains(xml, "<Reference URI=\"#" + nfcom.infNFCom.Id + "\">");
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
    }

    [TestMethod("Dada uma NFCom assinada, quando alterado um valor depois da assinatura, então a assinatura não confere")]
    public void DadaNFComAssinadaQuandoAlteradaEntaoAssinaturaNaoConfere()
    {
        // Arrange
        var xml = NFComDadosTeste.Preparar(NFComDadosTeste.Base()).ObterXmlString();

        // Act
        var adulterado = xml.Replace("<xNome>CLIENTE TESTE</xNome>", "<xNome>OUTRO CLIENTE</xNome>");

        // Assert
        Assert.AreNotEqual(xml, adulterado);
        Assert.IsFalse(CertificadoTeste.AssinaturaConfere(adulterado));
    }

    [TestMethod("Dada uma NFCom já assinada, quando assinada de novo, então substitui a assinatura e continua verificável")]
    public void DadaNFComJaAssinadaQuandoAssinadaDeNovoEntaoContinuaVerificavel()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Preparar(NFComDadosTeste.Base());
        nfcom.infNFCom.ide.verProc = "Teste 2.0";

        // Act
        nfcom.Assinar(CertificadoTeste.Certificado);
        var xml = nfcom.ObterXmlString();

        // Assert
        Assert.AreEqual(1, xml.Split("<Signature ").Length - 1);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
    }

    [TestMethod("Dada uma NFCom sem Id, quando assinada, então lança InvalidOperationException")]
    public void DadaNFComSemIdQuandoAssinadaEntaoLancaExcecao()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => nfcom.Assinar(CertificadoTeste.Certificado));
    }

    [TestMethod("Dada uma NFCom com Id, quando assinada sem certificado, então lança ArgumentNullException")]
    public void DadaNFComQuandoAssinadaSemCertificadoEntaoLancaArgumentNull()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();
        nfcom.GerarChave();

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => nfcom.Assinar(null!));
    }

    [TestMethod("Dada uma NFCom em emissão normal, quando adicionado o QR Code, então preenche qrCodNFCom sem sign")]
    public void DadaEmissaoNormalQuandoAdicionadoQrCodeEntaoSemSign()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();
        var chave = nfcom.GerarChave();

        // Act
        var qrCode = nfcom.AdicionarQrCode(UrlQrCodeSvrs, null!);

        // Assert
        Assert.AreEqual(UrlQrCodeSvrs + "?chNFCom=" + chave + "&tpAmb=2", qrCode);
        Assert.AreEqual(qrCode, nfcom.infNFComSupl.qrCodNFCom);
    }

    [TestMethod("Dada uma NFCom em contingência, quando adicionado o QR Code, então inclui sign verificável com a chave pública")]
    public void DadaContingenciaQuandoAdicionadoQrCodeEntaoIncluiSignVerificavel()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();
        nfcom.infNFCom.ide.tpEmis = TipoEmissaoNFCom.Contingencia;
        var chave = nfcom.GerarChave();

        // Act
        var qrCode = nfcom.AdicionarQrCode(UrlQrCodeSvrs, CertificadoTeste.Certificado);

        // Assert
        Assert.AreEqual("2", chave.Substring(34, 1), "tpEmis na chave");
        var indice = qrCode.IndexOf("&sign=", StringComparison.Ordinal);
        Assert.IsTrue(indice > 0, qrCode);
        var assinatura = Convert.FromBase64String(qrCode.Substring(indice + "&sign=".Length));
        using var rsa = CertificadoTeste.Certificado.GetRSAPublicKey()!;
        Assert.IsTrue(rsa.VerifyData(Encoding.UTF8.GetBytes(chave), assinatura, HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1));
    }

    [TestMethod("Dada uma NFCom em contingência, quando adicionado o QR Code sem certificado, então lança ArgumentNullException")]
    public void DadaContingenciaQuandoAdicionadoQrCodeSemCertificadoEntaoLanca()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();
        nfcom.infNFCom.ide.tpEmis = TipoEmissaoNFCom.Contingencia;
        nfcom.GerarChave();

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => nfcom.AdicionarQrCode(UrlQrCodeSvrs, null!));
    }

    [TestMethod("Dada uma NFCom sem chave, quando adicionado o QR Code, então lança InvalidOperationException")]
    public void DadaNFComSemChaveQuandoAdicionadoQrCodeEntaoLanca()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => nfcom.AdicionarQrCode(UrlQrCodeSvrs, CertificadoTeste.Certificado));
    }

    [TestMethod("Dada uma NFCom completa assinada, quando serializada e lida de volta, então o XML é idêntico e a assinatura confere")]
    public void DadaNFComCompletaQuandoSerializadaELidaEntaoXmlIdentico()
    {
        // Arrange
        var xml = NFComDadosTeste.Preparar(NFComDadosTeste.Completa()).ObterXmlString();

        // Act
        var lida = ExtNFCom.CarregarDeXmlString(xml);
        var xmlNovamente = lida.ObterXmlString();

        // Assert
        Assert.AreEqual(xml, xmlNovamente);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xmlNovamente));
        Assert.AreEqual(8, lida.infNFCom.det.Count);
        Assert.AreEqual(90.12345678m, lida.infNFCom.det[0].prod.vItemLiq);
    }

    [TestMethod("Dada uma NFCom completa com IBS/CBS, gSub e contingência, quando assinada e serializada, então é válida no XSD")]
    public void DadaNFComCompletaQuandoAssinadaEntaoValidaNoXsd()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Completa();

        // Act
        var xml = NFComDadosTeste.Preparar(nfcom).ObterXmlString();

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
        StringAssert.Contains(xml, "<IBSCBS>");
        StringAssert.Contains(xml, "<gSub>");
        StringAssert.Contains(xml, "&amp;sign=");
    }

    [TestMethod("Dadas NFComs de cada autorizador, quando preparadas com o QR Code da UF, então são válidas no XSD")]
    [DataRow(Estado.MG, "3106200")]
    [DataRow(Estado.MS, "5002704")]
    [DataRow(Estado.MT, "5103403")]
    [DataRow(Estado.SP, "3550308")]
    public void DadasNFComsDeCadaAutorizadorQuandoPreparadasEntaoValidasNoXsd(Estado uf, string cMun)
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();
        nfcom.infNFCom.ide.cUF = uf;
        nfcom.infNFCom.ide.cMunFG = cMun;
        nfcom.infNFCom.emit.enderEmit.UF = uf;
        nfcom.infNFCom.emit.enderEmit.cMun = cMun;

        // Act
        var xml = NFComDadosTeste.Preparar(nfcom).ObterXmlString();

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        StringAssert.StartsWith(nfcom.infNFComSupl.qrCodNFCom, EnderecadorNFCom.ObterUrls(uf, nfcom.infNFCom.ide.tpAmb).QrCode + "?chNFCom=");
    }

    [TestMethod("Dado um XML vazio, quando carregada a NFCom, então lança ArgumentException")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("  ")]
    public void DadoXmlVazioQuandoCarregadaEntaoLancaArgumentException(string? xml)
    {
        // Arrange / Act / Assert
        Assert.ThrowsException<ArgumentException>(() => ExtNFCom.CarregarDeXmlString(xml!));
    }

    [TestMethod("Dada uma NFCom nula, quando serializada, então lança ArgumentNullException")]
    public void DadaNFComNulaQuandoSerializadaEntaoLancaArgumentNull()
    {
        // Arrange
        NFComDocumento? nfcom = null;

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => nfcom!.ObterXmlString());
    }
}
