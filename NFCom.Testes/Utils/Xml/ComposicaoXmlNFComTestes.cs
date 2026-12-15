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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFCom.Testes.Comum;
using NFCom.Utils.Extensoes;
using NFCom.Utils.Xml;

namespace NFCom.Testes.Utils.Xml;

/// <summary>
/// Testes de <see cref="ComposicaoXmlNFCom"/>: nfcomProc e procEventoNFCom compostos sem reserializar (assinatura
/// preservada byte a byte), validade no XSD e extração de elementos.
/// </summary>
[TestClass]
public class ComposicaoXmlNFComTestes
{
    [TestMethod("Dada uma NFCom assinada e o protNFCom, quando montado o nfcomProc, então a NFCom fica idêntica, a assinatura confere e o XSD aceita")]
    public void DadaNFComEProtocoloQuandoMontadoNfcomProcEntaoPreservaAssinaturaEValida()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Preparar(NFComDadosTeste.Completa());
        var xmlNFCom = nfcom.ObterXmlString();
        var protNFCom = ComposicaoXmlNFCom.ExtrairElemento(RetornosSefazTeste.RetNFCom(nfcom.ObterChave()), "protNFCom")!;

        // Act
        var proc = ComposicaoXmlNFCom.MontarNfcomProc(xmlNFCom, protNFCom);

        // Assert
        StringAssert.StartsWith(proc, "<nfcomProc versao=\"1.00\" xmlns=\"http://www.portalfiscal.inf.br/nfcom\">");
        StringAssert.Contains(proc, xmlNFCom);
        StringAssert.Contains(proc, protNFCom);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(proc));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(proc));
    }

    [TestMethod("Dado o retNFCom inteiro no lugar do protNFCom, quando montado o nfcomProc, então o protNFCom é localizado dentro dele")]
    public void DadoRetNFComInteiroQuandoMontadoNfcomProcEntaoLocalizaProtocolo()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Preparar(NFComDadosTeste.Base());
        var retNFCom = RetornosSefazTeste.RetNFCom(nfcom.ObterChave());

        // Act
        var proc = ComposicaoXmlNFCom.MontarNfcomProc(nfcom.ObterXmlString(), retNFCom, "1.00");

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(proc));
        Assert.IsFalse(proc.Contains("<retNFCom"), "Somente o protNFCom entra no nfcomProc.");
    }

    [TestMethod("Dado um evento assinado e o retEventoNFCom, quando montado o procEventoNFCom, então o evento fica idêntico, a assinatura confere e o XSD aceita")]
    public void DadoEventoERetornoQuandoMontadoProcEventoEntaoPreservaAssinaturaEValida()
    {
        // Arrange
        var xmlEvento = EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var retEvento = RetornosSefazTeste.RetEventoNFCom(EventoDadosTeste.Chave);

        // Act
        var proc = ComposicaoXmlNFCom.MontarProcEvento(xmlEvento, retEvento);

        // Assert
        StringAssert.StartsWith(proc, "<procEventoNFCom versao=\"1.00\"");
        StringAssert.Contains(proc, xmlEvento);
        StringAssert.Contains(proc, retEvento);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(proc));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(proc));
    }

    [TestMethod("Dado um XML sem o elemento esperado, quando montado o nfcomProc, então lança InvalidOperationException")]
    public void DadoXmlSemElementoEsperadoQuandoMontadoEntaoLanca()
    {
        // Arrange
        var xmlNFCom = NFComDadosTeste.Preparar(NFComDadosTeste.Base()).ObterXmlString();

        // Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => ComposicaoXmlNFCom.MontarNfcomProc(xmlNFCom, RetornosSefazTeste.StatusServicoMg));

        // Assert
        StringAssert.Contains(excecao.Message, "protNFCom");
    }

    [TestMethod("Dado um XML vazio, quando montado o nfcomProc ou o procEventoNFCom, então lança ArgumentException")]
    public void DadoXmlVazioQuandoMontadoEntaoLancaArgumentException()
    {
        // Arrange
        const string protNFCom = "<protNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"/>";

        // Act / Assert
        Assert.ThrowsException<ArgumentException>(() => ComposicaoXmlNFCom.MontarNfcomProc("", protNFCom));
        Assert.ThrowsException<ArgumentException>(() => ComposicaoXmlNFCom.MontarNfcomProc("<NFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\"/>", " "));
        Assert.ThrowsException<ArgumentException>(() => ComposicaoXmlNFCom.MontarProcEvento(null!, "<x/>"));
    }

    [TestMethod("Dado um XML com o elemento, quando extraído, então devolve o primeiro elemento com o conteúdo original")]
    public void DadoXmlComElementoQuandoExtraidoEntaoDevolveOriginal()
    {
        // Arrange
        var retNFCom = RetornosSefazTeste.RejeicaoMg231;

        // Act
        var prot = ComposicaoXmlNFCom.ExtrairElemento(retNFCom, "protNFCom");
        var chave = ComposicaoXmlNFCom.ExtrairElemento(retNFCom, "chNFCom");

        // Assert
        StringAssert.StartsWith(prot, "<protNFCom versao=\"1.00\"");
        StringAssert.Contains(prot, "<digVal>2FJZQCV9wYNPoBhgq/ud6AL6o20=</digVal>");
        StringAssert.Contains(chave, RetornosSefazTeste.ChaveRejeicaoMg);
    }

    [TestMethod("Dado um XML sem o elemento ou com o elemento em outro namespace, quando extraído, então devolve null")]
    public void DadoXmlSemElementoQuandoExtraidoEntaoDevolveNull()
    {
        // Arrange
        const string outroNamespace = "<retNFCom xmlns=\"urn:outro\"><protNFCom/></retNFCom>";

        // Act
        var semElemento = ComposicaoXmlNFCom.ExtrairElemento(RetornosSefazTeste.StatusServicoMg, "protNFCom");
        var emOutroNamespace = ComposicaoXmlNFCom.ExtrairElemento(outroNamespace, "protNFCom");

        // Assert
        Assert.IsNull(semElemento);
        Assert.IsNull(emOutroNamespace);
    }

    [TestMethod("Dado um XML com DOCTYPE, quando extraído um elemento, então o DTD é recusado")]
    public void DadoXmlComDoctypeQuandoExtraidoEntaoRecusaDtd()
    {
        // Arrange
        const string xml = "<!DOCTYPE r [<!ENTITY e \"x\">]><r xmlns=\"http://www.portalfiscal.inf.br/nfcom\">&e;</r>";

        // Act / Assert
        Assert.ThrowsException<System.Xml.XmlException>(() => ComposicaoXmlNFCom.ExtrairElemento(xml, "r"));
    }
}
