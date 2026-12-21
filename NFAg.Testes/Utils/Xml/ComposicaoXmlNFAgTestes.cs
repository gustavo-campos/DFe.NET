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
using NFAg.Testes.Comum;
using NFAg.Utils.Extensoes;
using NFAg.Utils.Xml;

namespace NFAg.Testes.Utils.Xml;

/// <summary>
/// Testes de <see cref="ComposicaoXmlNFAg"/>: nfagProc e procEventoNFAg compostos sem reserializar (assinatura
/// preservada byte a byte), validade no XSD e extração de elementos.
/// </summary>
[TestClass]
public class ComposicaoXmlNFAgTestes
{
    [TestMethod("Dada uma NFAg assinada e o protNFAg, quando montado o nfagProc, então a NFAg fica idêntica, a assinatura confere e o XSD aceita")]
    public void DadaNFAgEProtocoloQuandoMontadoNFAgProcEntaoPreservaAssinaturaEValida()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Preparar(NFAgDadosTeste.Completa());
        var xmlNFAg = nfag.ObterXmlString();
        var protNFAg = ComposicaoXmlNFAg.ExtrairElemento(RetornosSefazTeste.RetNFAg(nfag.ObterChave()), "protNFAg")!;

        // Act
        var proc = ComposicaoXmlNFAg.MontarNFAgProc(xmlNFAg, protNFAg);

        // Assert
        StringAssert.StartsWith(proc, "<nfagProc versao=\"1.00\" xmlns=\"http://www.portalfiscal.inf.br/nfag\">");
        StringAssert.Contains(proc, xmlNFAg);
        StringAssert.Contains(proc, protNFAg);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(proc));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(proc));
    }

    [TestMethod("Dado o retNFAg inteiro no lugar do protNFAg, quando montado o nfagProc, então o protNFAg é localizado dentro dele")]
    public void DadoRetNFAgInteiroQuandoMontadoNFAgProcEntaoLocalizaProtocolo()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Preparar(NFAgDadosTeste.Base());
        var retNFAg = RetornosSefazTeste.RetNFAg(nfag.ObterChave());

        // Act
        var proc = ComposicaoXmlNFAg.MontarNFAgProc(nfag.ObterXmlString(), retNFAg, "1.00");

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(proc));
        Assert.IsFalse(proc.Contains("<retNFAg"), "Somente o protNFAg entra no nfagProc.");
    }

    [TestMethod("Dado um evento assinado e o retEventoNFAg, quando montado o procEventoNFAg, então o evento fica idêntico, a assinatura confere e o XSD aceita")]
    public void DadoEventoERetornoQuandoMontadoProcEventoEntaoPreservaAssinaturaEValida()
    {
        // Arrange
        var xmlEvento = EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var retEvento = RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave);

        // Act
        var proc = ComposicaoXmlNFAg.MontarProcEvento(xmlEvento, retEvento);

        // Assert
        StringAssert.StartsWith(proc, "<procEventoNFAg versao=\"1.00\"");
        StringAssert.Contains(proc, xmlEvento);
        StringAssert.Contains(proc, retEvento);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(proc));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(proc));
    }

    [TestMethod("Dado um XML sem o elemento esperado, quando montado o nfagProc, então lança InvalidOperationException")]
    public void DadoXmlSemElementoEsperadoQuandoMontadoEntaoLanca()
    {
        // Arrange
        var xmlNFAg = NFAgDadosTeste.Preparar(NFAgDadosTeste.Base()).ObterXmlString();

        // Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => ComposicaoXmlNFAg.MontarNFAgProc(xmlNFAg, RetornosSefazTeste.StatusServicoComRetorno));

        // Assert
        StringAssert.Contains(excecao.Message, "protNFAg");
    }

    [TestMethod("Dado um XML vazio, quando montado o nfagProc ou o procEventoNFAg, então lança ArgumentException")]
    public void DadoXmlVazioQuandoMontadoEntaoLancaArgumentException()
    {
        // Arrange
        const string protNFAg = "<protNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"/>";

        // Act / Assert
        Assert.ThrowsException<ArgumentException>(() => ComposicaoXmlNFAg.MontarNFAgProc("", protNFAg));
        Assert.ThrowsException<ArgumentException>(() => ComposicaoXmlNFAg.MontarNFAgProc("<NFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\"/>", " "));
        Assert.ThrowsException<ArgumentException>(() => ComposicaoXmlNFAg.MontarProcEvento(null!, "<x/>"));
    }

    [TestMethod("Dado um XML com o elemento, quando extraído, então devolve o primeiro elemento com o conteúdo original")]
    public void DadoXmlComElementoQuandoExtraidoEntaoDevolveOriginal()
    {
        // Arrange
        var retNFAg = RetornosSefazTeste.Rejeicao;

        // Act
        var prot = ComposicaoXmlNFAg.ExtrairElemento(retNFAg, "protNFAg");
        var chave = ComposicaoXmlNFAg.ExtrairElemento(retNFAg, "chNFAg");

        // Assert
        StringAssert.StartsWith(prot, "<protNFAg versao=\"1.00\"");
        StringAssert.Contains(prot, "<digVal>2FJZQCV9wYNPoBhgq/ud6AL6o20=</digVal>");
        StringAssert.Contains(chave, RetornosSefazTeste.ChaveRejeicao);
    }

    [TestMethod("Dado um XML sem o elemento ou com o elemento em outro namespace, quando extraído, então devolve null")]
    public void DadoXmlSemElementoQuandoExtraidoEntaoDevolveNull()
    {
        // Arrange
        const string outroNamespace = "<retNFAg xmlns=\"urn:outro\"><protNFAg/></retNFAg>";

        // Act
        var semElemento = ComposicaoXmlNFAg.ExtrairElemento(RetornosSefazTeste.StatusServicoComRetorno, "protNFAg");
        var emOutroNamespace = ComposicaoXmlNFAg.ExtrairElemento(outroNamespace, "protNFAg");

        // Assert
        Assert.IsNull(semElemento);
        Assert.IsNull(emOutroNamespace);
    }

    [TestMethod("Dado um XML com DOCTYPE, quando extraído um elemento, então o DTD é recusado")]
    public void DadoXmlComDoctypeQuandoExtraidoEntaoRecusaDtd()
    {
        // Arrange
        const string xml = "<!DOCTYPE r [<!ENTITY e \"x\">]><r xmlns=\"http://www.portalfiscal.inf.br/nfag\">&e;</r>";

        // Act / Assert
        Assert.ThrowsException<System.Xml.XmlException>(() => ComposicaoXmlNFAg.ExtrairElemento(xml, "r"));
    }
}
