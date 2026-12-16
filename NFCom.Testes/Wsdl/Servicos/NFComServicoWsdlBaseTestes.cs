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
using System.Linq;
using System.Xml;
using CTe.CTeOSDocumento.Common;
using DFe.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFCom.Servicos.Wsdl;
using NFCom.Testes.Comum;
using NFCom.Utils.Extensoes;
using NFCom.Wsdl.Servicos;

namespace NFCom.Testes.Wsdl.Servicos;

/// <summary>
/// Testes de <see cref="NFComServicoWsdlBase"/> e dos clientes concretos: envelope SOAP 1.2 com
/// <c>nfcomDadosMsg</c> (GZip + Base64 só na recepção), namespaces e soapAction por serviço e extração do retorno
/// de <c>nfcomResultMsg</c>.
/// </summary>
[TestClass]
public class NFComServicoWsdlBaseTestes
{
    private const string NamespaceNFCom = "http://www.portalfiscal.inf.br/nfcom";

    private static WsdlConfiguracao Configuracao()
    {
        return new WsdlConfiguracao { Url = "https://nfcom-homologacao.svrs.rs.gov.br/WS/NFComRecepcao/NFComRecepcao.asmx", TimeOut = 1000 };
    }

    private static XmlDocument Carregar(string xml)
    {
        var documento = new XmlDocument { PreserveWhitespace = true };
        documento.LoadXml(xml);
        return documento;
    }

    private static XmlElement DadosMsg(XmlDocument envelope, string namespaceWsdl)
    {
        var gerenciador = new XmlNamespaceManager(envelope.NameTable);
        gerenciador.AddNamespace("soap12", NFComServicoWsdlBase.NamespaceSoap12);
        gerenciador.AddNamespace("ws", namespaceWsdl);
        return (XmlElement)envelope.SelectSingleNode("/soap12:Envelope/soap12:Body/ws:nfcomDadosMsg", gerenciador)!;
    }

    [TestMethod("Dado cada cliente SOAP, quando lidos namespace, operação e soapAction, então seguem os WSDLs da NFCom")]
    [DataRow(typeof(NFComRecepcao), "NFComRecepcao", "nfcomRecepcao", true)]
    [DataRow(typeof(NFComConsulta), "NFComConsulta", "nfcomConsultaNF", false)]
    [DataRow(typeof(NFComStatusServico), "NFComStatusServico", "nfcomStatusServicoNF", false)]
    [DataRow(typeof(NFComRecepcaoEvento), "NFComRecepcaoEvento", "nfcomRecepcaoEvento", false)]
    public void DadoClienteQuandoLidosNamespaceESoapActionEntaoSeguemWsdl(Type tipo, string servico, string operacao, bool compacta)
    {
        // Arrange
        var cliente = (NFComServicoWsdlBase)Activator.CreateInstance(tipo, Configuracao())!;

        // Act
        var namespaceWsdl = cliente.NamespaceWsdl;
        var soapAction = cliente.SoapAction;

        // Assert
        Assert.AreEqual(servico, cliente.NomeServico);
        Assert.AreEqual(operacao, cliente.NomeOperacao);
        Assert.AreEqual(compacta, cliente.CompactarMensagem);
        Assert.AreEqual("http://www.portalfiscal.inf.br/nfcom/wsdl/" + servico, namespaceWsdl);
        Assert.AreEqual("http://www.portalfiscal.inf.br/nfcom/wsdl/" + servico + "/" + operacao, soapAction);
        Assert.AreEqual(Configuracao().Url, cliente.Url);
    }

    [TestMethod("Dada uma NFCom assinada, quando montado o envelope da recepção, então nfcomDadosMsg é Base64 de GZip que descompacta no XML original")]
    public void DadaNFComQuandoMontadoEnvelopeDaRecepcaoEntaoBase64DeGzip()
    {
        // Arrange
        var xml = NFComDadosTeste.Preparar(NFComDadosTeste.Base()).ObterXmlString();
        var cliente = new NFComRecepcao(Configuracao());

        // Act
        var envelope = cliente.MontarEnvelope(Carregar(xml));

        // Assert
        Assert.AreEqual("Envelope", envelope.DocumentElement!.LocalName);
        Assert.AreEqual(NFComServicoWsdlBase.NamespaceSoap12, envelope.DocumentElement.NamespaceURI);
        var dados = DadosMsg(envelope, cliente.NamespaceWsdl);
        Assert.IsNotNull(dados, envelope.OuterXml);
        Assert.IsFalse(dados.ChildNodes.Cast<XmlNode>().Any(n => n.NodeType == XmlNodeType.Element), "A recepção envia texto, não XML.");
        var bytes = Convert.FromBase64String(dados.InnerText);
        Assert.AreEqual(0x1f, bytes[0]);
        Assert.AreEqual(0x8b, bytes[1]);
        Assert.AreEqual(xml, Compressao.Unzip(bytes));
        Assert.IsNull(envelope.SelectSingleNode("//*[local-name()='Header']"), "O SOAP Header não é informado.");
    }

    [TestMethod("Dado um elemento em vez de documento, quando montado o envelope da recepção, então compacta o mesmo XML")]
    public void DadoElementoQuandoMontadoEnvelopeDaRecepcaoEntaoCompactaMesmoXml()
    {
        // Arrange
        var xml = NFComDadosTeste.Preparar(NFComDadosTeste.Base()).ObterXmlString();
        var elemento = Carregar(xml).DocumentElement!;
        var cliente = new NFComRecepcao(Configuracao());

        // Act
        var envelope = cliente.MontarEnvelope(elemento);

        // Assert
        Assert.AreEqual(xml, Compressao.Unzip(Convert.FromBase64String(DadosMsg(envelope, cliente.NamespaceWsdl).InnerText)));
    }

    [TestMethod("Dados os serviços sem compactação, quando montado o envelope, então a mensagem vai como XML filho de nfcomDadosMsg")]
    [DataRow(typeof(NFComConsulta), "<consSitNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"><tpAmb>2</tpAmb><xServ>CONSULTAR</xServ><chNFCom>31261208698543000136620018973381901027711979</chNFCom></consSitNFCom>")]
    [DataRow(typeof(NFComStatusServico), "<consStatServNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"><tpAmb>2</tpAmb><xServ>STATUS</xServ></consStatServNFCom>")]
    [DataRow(typeof(NFComRecepcaoEvento), null)]
    public void DadosServicosSemCompactacaoQuandoMontadoEnvelopeEntaoXmlFilho(Type tipo, string? xml)
    {
        // Arrange
        xml ??= EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var cliente = (NFComServicoWsdlBase)Activator.CreateInstance(tipo, Configuracao())!;

        // Act
        var envelope = cliente.MontarEnvelope(Carregar(xml));

        // Assert
        var dados = DadosMsg(envelope, cliente.NamespaceWsdl);
        Assert.IsNotNull(dados, envelope.OuterXml);
        var filhos = dados.ChildNodes.Cast<XmlNode>().Where(n => n.NodeType == XmlNodeType.Element).ToList();
        Assert.AreEqual(1, filhos.Count);
        Assert.AreEqual(NamespaceNFCom, filhos[0].NamespaceURI);
        Assert.AreEqual(Carregar(xml).DocumentElement!.LocalName, filhos[0].LocalName);
        Assert.AreEqual(xml, filhos[0].OuterXml);
    }

    [TestMethod("Dado um evento assinado, quando montado o envelope da recepção de evento, então a assinatura continua verificável dentro do envelope")]
    public void DadoEventoAssinadoQuandoMontadoEnvelopeEntaoAssinaturaVerificavel()
    {
        // Arrange
        var xml = EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var cliente = new NFComRecepcaoEvento(Configuracao());

        // Act
        var envelope = cliente.MontarEnvelope(Carregar(xml));

        // Assert
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(DadosMsg(envelope, cliente.NamespaceWsdl).FirstChild!.OuterXml));
    }

    [TestMethod("Dada uma mensagem nula ou vazia, quando montado o envelope, então lança exceção de argumento")]
    public void DadaMensagemNulaOuVaziaQuandoMontadoEnvelopeEntaoLanca()
    {
        // Arrange
        var cliente = new NFComStatusServico(Configuracao());

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => cliente.MontarEnvelope(null!));
        Assert.ThrowsException<ArgumentException>(() => cliente.MontarEnvelope(new XmlDocument()));
    }

    [TestMethod("Dada uma configuração nula ou sem URL, quando criado o cliente, então lança exceção de argumento")]
    public void DadaConfiguracaoInvalidaQuandoCriadoClienteEntaoLanca()
    {
        // Arrange
        var semUrl = new WsdlConfiguracao { Url = " " };

        // Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => new NFComConsulta(null!));
        Assert.ThrowsException<ArgumentException>(() => new NFComConsulta(semUrl));
    }

    [TestMethod("Dada uma resposta SOAP com nfcomResultMsg, quando extraído o retorno, então devolve o primeiro elemento filho")]
    public void DadaRespostaComResultMsgQuandoExtraidoEntaoDevolvePrimeiroElemento()
    {
        // Arrange
        var resposta = "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body>"
                     + "<nfcomResultMsg xmlns=\"http://www.portalfiscal.inf.br/nfcom/wsdl/NFComStatusServico\">\r\n  <!-- comentario -->"
                     + RetornosSefazTeste.StatusServicoMg + "</nfcomResultMsg></soap:Body></soap:Envelope>";

        // Act
        var retorno = NFComServicoWsdlBase.ExtrairRetorno(resposta);

        // Assert
        Assert.AreEqual("retConsStatServNFCom", retorno.LocalName);
        Assert.AreEqual(NamespaceNFCom, retorno.NamespaceURI);
        Assert.AreEqual(RetornosSefazTeste.StatusServicoMg, retorno.OuterXml);
    }

    [TestMethod("Dada uma resposta SOAP com a grafia do MOC (NFComResultMsg e namespace .../NFCom/wsdl/...), quando extraído o retorno, então devolve o elemento de retorno")]
    [DataRow("NFComResultMsg", "http://www.portalfiscal.inf.br/NFCom/wsdl/NFComStatusServico")]
    [DataRow("NFCOMRESULTMSG", "http://www.portalfiscal.inf.br/nfcom/wsdl/NFComStatusServico")]
    [DataRow("nfcomResultMsg", "http://www.portalfiscal.inf.br/NFCom/wsdl/NFComStatusServico")]
    public void DadaRespostaComGrafiaDoMocQuandoExtraidoEntaoDevolveRetorno(string elemento, string namespaceWsdl)
    {
        // Arrange
        var resposta = "<?xml version=\"1.0\" encoding=\"utf-8\"?><env:Envelope xmlns:env=\"http://www.w3.org/2003/05/soap-envelope\"><env:Header/><env:Body>"
                     + "<" + elemento + " xmlns=\"" + namespaceWsdl + "\">" + RetornosSefazTeste.StatusServicoMg + "</" + elemento + "></env:Body></env:Envelope>";

        // Act
        var retorno = NFComServicoWsdlBase.ExtrairRetorno(resposta);

        // Assert
        Assert.AreEqual("retConsStatServNFCom", retorno.LocalName);
        Assert.AreEqual(NamespaceNFCom, retorno.NamespaceURI);
        Assert.AreEqual(RetornosSefazTeste.StatusServicoMg, retorno.OuterXml);
    }

    [TestMethod("Dada uma resposta SOAP sem nfcomResultMsg ou sem elemento de retorno, quando extraído, então lança InvalidOperationException com mensagem clara")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><soap:Fault><soap:Reason>erro</soap:Reason></soap:Fault></soap:Body></soap:Envelope>")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><nfcomResultMsg xmlns=\"http://www.portalfiscal.inf.br/nfcom/wsdl/NFComRecepcao\">H4sIAAAA</nfcomResultMsg></soap:Body></soap:Envelope>")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><nfcomResultMsg xmlns=\"http://www.portalfiscal.inf.br/nfcom/wsdl/NFComRecepcao\"/></soap:Body></soap:Envelope>")]
    public void DadaRespostaSemRetornoQuandoExtraidoEntaoLancaComMensagemClara(string resposta)
    {
        // Arrange / Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => NFComServicoWsdlBase.ExtrairRetorno(resposta));

        // Assert
        StringAssert.Contains(excecao.Message, "nfcomResultMsg");
        StringAssert.Contains(excecao.Message, resposta);
    }

    [TestMethod("Dado cada serviço, quando criado o cliente pela fábrica padrão, então devolve o cliente SOAP correspondente")]
    [DataRow(ServicoNFCom.Recepcao, typeof(NFComRecepcao))]
    [DataRow(ServicoNFCom.Consulta, typeof(NFComConsulta))]
    [DataRow(ServicoNFCom.StatusServico, typeof(NFComStatusServico))]
    [DataRow(ServicoNFCom.RecepcaoEvento, typeof(NFComRecepcaoEvento))]
    public void DadoServicoQuandoCriadoPelaFabricaEntaoDevolveClienteCorrespondente(ServicoNFCom servico, Type esperado)
    {
        // Arrange
        var fabrica = new NFComWsdlFactory();

        // Act
        var cliente = fabrica.Criar(servico, Configuracao());

        // Assert
        Assert.IsInstanceOfType(cliente, esperado);
    }
}
