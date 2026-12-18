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
using NF3e.Testes.Comum;
using NF3e.Utils.Extensoes;
using NF3e.Utils.Xml;

namespace NF3e.Testes.Utils.Xml;

/// <summary>
/// Testes de <see cref="ComposicaoXmlNF3e"/>: nf3eProc e procEventoNF3e compostos sem reserializar (assinatura
/// preservada byte a byte), validade no XSD e extração de elementos.
/// </summary>
[TestClass]
public class ComposicaoXmlNF3eTestes
{
    [TestMethod("Dada uma NF3e assinada e o protNF3e, quando montado o nf3eProc, então a NF3e fica idêntica, a assinatura confere e o XSD aceita")]
    public void DadaNF3eEProtocoloQuandoMontadoNf3eProcEntaoPreservaAssinaturaEValida()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Preparar(NF3eDadosTeste.Completa());
        var xmlNF3e = nf3e.ObterXmlString();
        var protNF3e = ComposicaoXmlNF3e.ExtrairElemento(RetornosSefazTeste.RetNF3e(nf3e.ObterChave()), "protNF3e")!;

        // Act
        var proc = ComposicaoXmlNF3e.MontarNf3eProc(xmlNF3e, protNF3e);

        // Assert
        StringAssert.StartsWith(proc, "<nf3eProc versao=\"1.00\" xmlns=\"http://www.portalfiscal.inf.br/nf3e\">");
        StringAssert.Contains(proc, xmlNF3e);
        StringAssert.Contains(proc, protNF3e);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(proc));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(proc));
    }

    [TestMethod("Dado o retNF3e inteiro no lugar do protNF3e, quando montado o nf3eProc, então o protNF3e é localizado dentro dele")]
    public void DadoRetNF3eInteiroQuandoMontadoNf3eProcEntaoLocalizaProtocolo()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Preparar(NF3eDadosTeste.Base());
        var retNF3e = RetornosSefazTeste.RetNF3e(nf3e.ObterChave());

        // Act
        var proc = ComposicaoXmlNF3e.MontarNf3eProc(nf3e.ObterXmlString(), retNF3e, "1.00");

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(proc));
        Assert.IsFalse(proc.Contains("<retNF3e"), "Somente o protNF3e entra no nf3eProc.");
    }

    [TestMethod("Dado um evento assinado e o retEventoNF3e, quando montado o procEventoNF3e, então o evento fica idêntico, a assinatura confere e o XSD aceita")]
    public void DadoEventoERetornoQuandoMontadoProcEventoEntaoPreservaAssinaturaEValida()
    {
        // Arrange
        var xmlEvento = EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var retEvento = RetornosSefazTeste.RetEventoNF3e(EventoDadosTeste.Chave);

        // Act
        var proc = ComposicaoXmlNF3e.MontarProcEvento(xmlEvento, retEvento);

        // Assert
        StringAssert.StartsWith(proc, "<procEventoNF3e versao=\"1.00\"");
        StringAssert.Contains(proc, xmlEvento);
        StringAssert.Contains(proc, retEvento);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(proc));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(proc));
    }

    [TestMethod("Dado um XML sem o elemento esperado, quando montado o nf3eProc, então lança InvalidOperationException")]
    public void DadoXmlSemElementoEsperadoQuandoMontadoEntaoLanca()
    {
        // Arrange
        var xmlNF3e = NF3eDadosTeste.Preparar(NF3eDadosTeste.Base()).ObterXmlString();

        // Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => ComposicaoXmlNF3e.MontarNf3eProc(xmlNF3e, RetornosSefazTeste.StatusServicoMg));

        // Assert
        StringAssert.Contains(excecao.Message, "protNF3e");
    }

    [TestMethod("Dado um XML vazio, quando montado o nf3eProc ou o procEventoNF3e, então lança ArgumentException")]
    public void DadoXmlVazioQuandoMontadoEntaoLancaArgumentException()
    {
        // Arrange
        const string protNF3e = "<protNF3e xmlns=\"http://www.portalfiscal.inf.br/nf3e\" versao=\"1.00\"/>";

        // Act / Assert
        Assert.ThrowsException<ArgumentException>(() => ComposicaoXmlNF3e.MontarNf3eProc("", protNF3e));
        Assert.ThrowsException<ArgumentException>(() => ComposicaoXmlNF3e.MontarNf3eProc("<NF3e xmlns=\"http://www.portalfiscal.inf.br/nf3e\"/>", " "));
        Assert.ThrowsException<ArgumentException>(() => ComposicaoXmlNF3e.MontarProcEvento(null!, "<x/>"));
    }

    [TestMethod("Dado um XML com o elemento, quando extraído, então devolve o primeiro elemento com o conteúdo original")]
    public void DadoXmlComElementoQuandoExtraidoEntaoDevolveOriginal()
    {
        // Arrange
        var retNF3e = RetornosSefazTeste.RejeicaoMg231;

        // Act
        var prot = ComposicaoXmlNF3e.ExtrairElemento(retNF3e, "protNF3e");
        var chave = ComposicaoXmlNF3e.ExtrairElemento(retNF3e, "chNF3e");

        // Assert
        StringAssert.StartsWith(prot, "<protNF3e versao=\"1.00\"");
        StringAssert.Contains(prot, "<digVal>2FJZQCV9wYNPoBhgq/ud6AL6o20=</digVal>");
        StringAssert.Contains(chave, RetornosSefazTeste.ChaveRejeicaoMg);
    }

    [TestMethod("Dado um XML sem o elemento ou com o elemento em outro namespace, quando extraído, então devolve null")]
    public void DadoXmlSemElementoQuandoExtraidoEntaoDevolveNull()
    {
        // Arrange
        const string outroNamespace = "<retNF3e xmlns=\"urn:outro\"><protNF3e/></retNF3e>";

        // Act
        var semElemento = ComposicaoXmlNF3e.ExtrairElemento(RetornosSefazTeste.StatusServicoMg, "protNF3e");
        var emOutroNamespace = ComposicaoXmlNF3e.ExtrairElemento(outroNamespace, "protNF3e");

        // Assert
        Assert.IsNull(semElemento);
        Assert.IsNull(emOutroNamespace);
    }

    [TestMethod("Dado um XML com DOCTYPE, quando extraído um elemento, então o DTD é recusado")]
    public void DadoXmlComDoctypeQuandoExtraidoEntaoRecusaDtd()
    {
        // Arrange
        const string xml = "<!DOCTYPE r [<!ENTITY e \"x\">]><r xmlns=\"http://www.portalfiscal.inf.br/nf3e\">&e;</r>";

        // Act / Assert
        Assert.ThrowsException<System.Xml.XmlException>(() => ComposicaoXmlNF3e.ExtrairElemento(xml, "r"));
    }
}
