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
using NF3e.Classes.Servicos;
using NF3e.Servicos.Wsdl;
using NF3e.Testes.Comum;
using NF3e.Utils.Extensoes;
using NF3e.Wsdl.Servicos;

namespace NF3e.Testes.Wsdl.Servicos;

/// <summary>
/// Testes de <see cref="NF3eServicoWsdlBase"/> e dos clientes concretos: envelope SOAP 1.2 com
/// <c>nf3eDadosMsg</c> (GZip + Base64 só na recepção), namespaces e soapAction por serviço e extração do retorno
/// de <c>nf3eResultMsg</c>.
/// </summary>
[TestClass]
public class NF3eServicoWsdlBaseTestes
{
    private const string NamespaceNF3e = "http://www.portalfiscal.inf.br/nf3e";

    private static WsdlConfiguracao Configuracao()
    {
        return new WsdlConfiguracao { Url = "https://nf3e-homologacao.svrs.rs.gov.br/ws/nf3eRecepcaoSinc/nf3eRecepcaoSinc.asmx", TimeOut = 1000 };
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
        gerenciador.AddNamespace("soap12", NF3eServicoWsdlBase.NamespaceSoap12);
        gerenciador.AddNamespace("ws", namespaceWsdl);
        return (XmlElement)envelope.SelectSingleNode("/soap12:Envelope/soap12:Body/ws:nf3eDadosMsg", gerenciador)!;
    }

    [TestMethod("Dado cada cliente SOAP, quando lidos namespace, operação e soapAction, então seguem os WSDLs da NF3e")]
    [DataRow(typeof(NF3eRecepcaoSinc), "NF3eRecepcaoSinc", "nf3eRecepcao", true)]
    [DataRow(typeof(NF3eConsulta), "NF3eConsulta", "nf3eConsultaNF", false)]
    [DataRow(typeof(NF3eStatusServico), "NF3eStatusServico", "nf3eStatusServicoNF", false)]
    [DataRow(typeof(NF3eRecepcaoEvento), "NF3eRecepcaoEvento", "nf3eRecepcaoEvento", false)]
    public void DadoClienteQuandoLidosNamespaceESoapActionEntaoSeguemWsdl(Type tipo, string servico, string operacao, bool compacta)
    {
        // Arrange
        var cliente = (NF3eServicoWsdlBase)Activator.CreateInstance(tipo, Configuracao())!;

        // Act
        var namespaceWsdl = cliente.NamespaceWsdl;
        var soapAction = cliente.SoapAction;

        // Assert
        Assert.AreEqual(servico, cliente.NomeServico);
        Assert.AreEqual(operacao, cliente.NomeOperacao);
        Assert.AreEqual(compacta, cliente.CompactarMensagem);
        Assert.AreEqual("http://www.portalfiscal.inf.br/nf3e/wsdl/" + servico, namespaceWsdl);
        Assert.AreEqual("http://www.portalfiscal.inf.br/nf3e/wsdl/" + servico + "/" + operacao, soapAction);
        Assert.AreEqual(Configuracao().Url, cliente.Url);
    }

    [TestMethod("Dado o contrato do WSDL de MT, quando montado o envelope da recepção, então namespace e soapAction são NF3eRecepcao")]
    public void DadoContratoDeMtQuandoMontadoEnvelopeEntaoNamespaceDeMt()
    {
        // Arrange
        var cliente = new NF3eRecepcaoSinc(Configuracao(), "NF3eRecepcao", "nf3eRecepcao");
        var xml = NF3eDadosTeste.Preparar(NF3eDadosTeste.Base()).ObterXmlString();

        // Act
        var envelope = cliente.MontarEnvelope(Carregar(xml));

        // Assert
        Assert.AreEqual("http://www.portalfiscal.inf.br/nf3e/wsdl/NF3eRecepcao", cliente.NamespaceWsdl);
        Assert.AreEqual("http://www.portalfiscal.inf.br/nf3e/wsdl/NF3eRecepcao/nf3eRecepcao", cliente.SoapAction);
        Assert.IsNotNull(DadosMsg(envelope, "http://www.portalfiscal.inf.br/nf3e/wsdl/NF3eRecepcao"), envelope.OuterXml);
        Assert.IsTrue(cliente.CompactarMensagem);
    }

    [TestMethod("Dado o contrato do WSDL de MG e PR, quando lida a soapAction, então a operação tem inicial maiúscula")]
    [DataRow(typeof(NF3eRecepcaoSinc), "NF3eRecepcaoSinc", "NF3eRecepcao")]
    [DataRow(typeof(NF3eConsulta), "NF3eConsulta", "NF3eConsultaNF")]
    [DataRow(typeof(NF3eStatusServico), "NF3eStatusServico", "NF3eStatusServicoNF")]
    [DataRow(typeof(NF3eRecepcaoEvento), "NF3eRecepcaoEvento", "NF3eRecepcaoEvento")]
    public void DadoContratoDeMgPrQuandoLidaSoapActionEntaoOperacaoMaiuscula(Type tipo, string servico, string operacao)
    {
        // Arrange
        var cliente = (NF3eServicoWsdlBase)Activator.CreateInstance(tipo, Configuracao(), servico, operacao)!;

        // Act
        var soapAction = cliente.SoapAction;

        // Assert
        Assert.AreEqual("http://www.portalfiscal.inf.br/nf3e/wsdl/" + servico + "/" + operacao, soapAction);
    }

    [TestMethod("Dado um contrato com nome vazio, quando criado, então lança ArgumentException")]
    [DataRow("", "nf3eRecepcao")]
    [DataRow("NF3eRecepcao", " ")]
    public void DadoContratoVazioQuandoCriadoEntaoLancaExcecao(string servico, string operacao)
    {
        Assert.ThrowsException<ArgumentException>(() => new ContratoSoapNF3e(servico, operacao));
    }

    [TestMethod("Dada uma NF3e assinada, quando montado o envelope da recepção, então nf3eDadosMsg é Base64 de GZip que descompacta no XML original")]
    public void DadaNF3eQuandoMontadoEnvelopeDaRecepcaoEntaoBase64DeGzip()
    {
        // Arrange
        var xml = NF3eDadosTeste.Preparar(NF3eDadosTeste.Base()).ObterXmlString();
        var cliente = new NF3eRecepcaoSinc(Configuracao());

        // Act
        var envelope = cliente.MontarEnvelope(Carregar(xml));

        // Assert
        Assert.AreEqual("Envelope", envelope.DocumentElement!.LocalName);
        Assert.AreEqual(NF3eServicoWsdlBase.NamespaceSoap12, envelope.DocumentElement.NamespaceURI);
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
        var xml = NF3eDadosTeste.Preparar(NF3eDadosTeste.Base()).ObterXmlString();
        var elemento = Carregar(xml).DocumentElement!;
        var cliente = new NF3eRecepcaoSinc(Configuracao());

        // Act
        var envelope = cliente.MontarEnvelope(elemento);

        // Assert
        Assert.AreEqual(xml, Compressao.Unzip(Convert.FromBase64String(DadosMsg(envelope, cliente.NamespaceWsdl).InnerText)));
    }

    [TestMethod("Dados os serviços sem compactação, quando montado o envelope, então a mensagem vai como XML filho de nf3eDadosMsg")]
    [DataRow(typeof(NF3eConsulta), "<consSitNF3e xmlns=\"http://www.portalfiscal.inf.br/nf3e\" versao=\"1.00\"><tpAmb>2</tpAmb><xServ>CONSULTAR</xServ><chNF3e>31261208698543000136660018973381901027711979</chNF3e></consSitNF3e>")]
    [DataRow(typeof(NF3eStatusServico), "<consStatServNF3e xmlns=\"http://www.portalfiscal.inf.br/nf3e\" versao=\"1.00\"><tpAmb>2</tpAmb><xServ>STATUS</xServ></consStatServNF3e>")]
    [DataRow(typeof(NF3eRecepcaoEvento), null)]
    public void DadosServicosSemCompactacaoQuandoMontadoEnvelopeEntaoXmlFilho(Type tipo, string? xml)
    {
        // Arrange
        xml ??= EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var cliente = (NF3eServicoWsdlBase)Activator.CreateInstance(tipo, Configuracao())!;

        // Act
        var envelope = cliente.MontarEnvelope(Carregar(xml));

        // Assert
        var dados = DadosMsg(envelope, cliente.NamespaceWsdl);
        Assert.IsNotNull(dados, envelope.OuterXml);
        var filhos = dados.ChildNodes.Cast<XmlNode>().Where(n => n.NodeType == XmlNodeType.Element).ToList();
        Assert.AreEqual(1, filhos.Count);
        Assert.AreEqual(NamespaceNF3e, filhos[0].NamespaceURI);
        Assert.AreEqual(Carregar(xml).DocumentElement!.LocalName, filhos[0].LocalName);
        Assert.AreEqual(xml, filhos[0].OuterXml);
    }

    [TestMethod("Dado um evento assinado, quando montado o envelope da recepção de evento, então a assinatura continua verificável dentro do envelope")]
    public void DadoEventoAssinadoQuandoMontadoEnvelopeEntaoAssinaturaVerificavel()
    {
        // Arrange
        var xml = EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var cliente = new NF3eRecepcaoEvento(Configuracao());

        // Act
        var envelope = cliente.MontarEnvelope(Carregar(xml));

        // Assert
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(DadosMsg(envelope, cliente.NamespaceWsdl).FirstChild!.OuterXml));
    }

    [TestMethod("Dada uma mensagem nula ou vazia, quando montado o envelope, então lança exceção de argumento")]
    public void DadaMensagemNulaOuVaziaQuandoMontadoEnvelopeEntaoLanca()
    {
        // Arrange
        var cliente = new NF3eStatusServico(Configuracao());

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
        Assert.ThrowsException<ArgumentNullException>(() => new NF3eConsulta(null!));
        Assert.ThrowsException<ArgumentException>(() => new NF3eConsulta(semUrl));
    }

    [TestMethod("Dada uma resposta SOAP com nf3eResultMsg, quando extraído o retorno, então devolve o primeiro elemento filho")]
    public void DadaRespostaComResultMsgQuandoExtraidoEntaoDevolvePrimeiroElemento()
    {
        // Arrange
        var resposta = "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body>"
                     + "<nf3eResultMsg xmlns=\"http://www.portalfiscal.inf.br/nf3e/wsdl/NF3eStatusServico\">\r\n  <!-- comentario -->"
                     + RetornosSefazTeste.StatusServicoMg + "</nf3eResultMsg></soap:Body></soap:Envelope>";

        // Act
        var retorno = NF3eServicoWsdlBase.ExtrairRetorno(resposta);

        // Assert
        Assert.AreEqual("retConsStatServNF3e", retorno.LocalName);
        Assert.AreEqual(NamespaceNF3e, retorno.NamespaceURI);
        Assert.AreEqual(RetornosSefazTeste.StatusServicoMg, retorno.OuterXml);
    }

    [TestMethod("Dada uma resposta SOAP com a grafia do MOC (NF3eResultMsg e namespace .../NF3e/wsdl/...), quando extraído o retorno, então devolve o elemento de retorno")]
    [DataRow("NF3eResultMsg", "http://www.portalfiscal.inf.br/NF3e/wsdl/NF3eStatusServico")]
    [DataRow("NF3ERESULTMSG", "http://www.portalfiscal.inf.br/nf3e/wsdl/NF3eStatusServico")]
    [DataRow("nf3eResultMsg", "http://www.portalfiscal.inf.br/NF3e/wsdl/NF3eStatusServico")]
    public void DadaRespostaComGrafiaDoMocQuandoExtraidoEntaoDevolveRetorno(string elemento, string namespaceWsdl)
    {
        // Arrange
        var resposta = "<?xml version=\"1.0\" encoding=\"utf-8\"?><env:Envelope xmlns:env=\"http://www.w3.org/2003/05/soap-envelope\"><env:Header/><env:Body>"
                     + "<" + elemento + " xmlns=\"" + namespaceWsdl + "\">" + RetornosSefazTeste.StatusServicoMg + "</" + elemento + "></env:Body></env:Envelope>";

        // Act
        var retorno = NF3eServicoWsdlBase.ExtrairRetorno(resposta);

        // Assert
        Assert.AreEqual("retConsStatServNF3e", retorno.LocalName);
        Assert.AreEqual(NamespaceNF3e, retorno.NamespaceURI);
        Assert.AreEqual(RetornosSefazTeste.StatusServicoMg, retorno.OuterXml);
    }

    [TestMethod("Dada a resposta real do PR (invólucro {operação}Result em vez de nf3eResultMsg), quando extraído o retorno, então devolve o elemento de retorno")]
    [DataRow("<env:Envelope xmlns:env=\"http://www.w3.org/2003/05/soap-envelope\" xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><env:Header><nf3eCabecMsg xmlns=\"http://www.portalfiscal.inf.br/nf3e\"><cUF xmlns=\"http://www.portalfiscal.inf.br/nf3e\">41</cUF><versaoDados xmlns=\"http://www.portalfiscal.inf.br/nf3e\">1.00</versaoDados></nf3eCabecMsg></env:Header><env:Body xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><nf3eStatusServicoNFResult xmlns=\"http://www.portalfiscal.inf.br/nf3e/wsdl/NF3eStatusServico\"><retConsStatServNF3e xmlns=\"http://www.portalfiscal.inf.br/nf3e\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>PR-v1.3.30</verAplic><cStat>107</cStat><xMotivo>Servico em Operacao</xMotivo><cUF>41</cUF><dhRecbto>2026-12-21T12:11:00-03:00</dhRecbto><tMed>1</tMed></retConsStatServNF3e></nf3eStatusServicoNFResult></env:Body></env:Envelope>", "retConsStatServNF3e", "107")]
    [DataRow("<env:Envelope xmlns:env=\"http://www.w3.org/2003/05/soap-envelope\" xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><env:Header/><env:Body xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><nf3eRecepcaoLoteResult xmlns=\"http://www.portalfiscal.inf.br/nf3e/wsdl/NF3eConsulta\"><retConsSitNF3e xmlns=\"http://www.portalfiscal.inf.br/nf3e\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>PR-v1.3.30</verAplic><cStat>217</cStat><xMotivo>NF3e nao consta na base de dados da SEFAZ</xMotivo><cUF>41</cUF></retConsSitNF3e></nf3eRecepcaoLoteResult></env:Body></env:Envelope>", "retConsSitNF3e", "217")]
    public void DadaRespostaDoPrQuandoExtraidoEntaoDevolveRetorno(string resposta, string elemento, string cStat)
    {
        // Act
        var retorno = NF3eServicoWsdlBase.ExtrairRetorno(resposta);

        // Assert
        Assert.AreEqual(elemento, retorno.LocalName);
        Assert.AreEqual(NamespaceNF3e, retorno.NamespaceURI);
        Assert.AreEqual(cStat, retorno["cStat", NamespaceNF3e]!.InnerText);
    }

    [TestMethod("Dada uma resposta SOAP sem invólucro, com o retorno direto no Body, quando extraído, então devolve o retorno")]
    public void DadaRespostaComRetornoDiretoNoBodyQuandoExtraidoEntaoDevolveRetorno()
    {
        // Arrange
        var resposta = "<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body>" + RetornosSefazTeste.StatusServicoMg + "</soap:Body></soap:Envelope>";

        // Act
        var retorno = NF3eServicoWsdlBase.ExtrairRetorno(resposta);

        // Assert
        Assert.AreEqual(RetornosSefazTeste.StatusServicoMg, retorno.OuterXml);
    }

    [TestMethod("Dada uma resposta SOAP sem nf3eResultMsg ou sem elemento de retorno, quando extraído, então lança InvalidOperationException com mensagem clara")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><soap:Fault><soap:Reason>erro</soap:Reason></soap:Fault></soap:Body></soap:Envelope>")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><nf3eResultMsg xmlns=\"http://www.portalfiscal.inf.br/nf3e/wsdl/NF3eRecepcaoSinc\">H4sIAAAA</nf3eResultMsg></soap:Body></soap:Envelope>")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><nf3eResultMsg xmlns=\"http://www.portalfiscal.inf.br/nf3e/wsdl/NF3eRecepcaoSinc\"/></soap:Body></soap:Envelope>")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><nf3eRecepcaoResult xmlns=\"http://www.portalfiscal.inf.br/nf3e/wsdl/NF3eRecepcao\"/></soap:Body></soap:Envelope>")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body/></soap:Envelope>")]
    public void DadaRespostaSemRetornoQuandoExtraidoEntaoLancaComMensagemClara(string resposta)
    {
        // Arrange / Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => NF3eServicoWsdlBase.ExtrairRetorno(resposta));

        // Assert
        StringAssert.Contains(excecao.Message, "nf3eResultMsg");
        StringAssert.Contains(excecao.Message, resposta);
    }

    [TestMethod("Dado cada serviço, quando criado o cliente pela fábrica padrão, então devolve o cliente SOAP correspondente")]
    [DataRow(ServicoNF3e.Recepcao, typeof(NF3eRecepcaoSinc))]
    [DataRow(ServicoNF3e.Consulta, typeof(NF3eConsulta))]
    [DataRow(ServicoNF3e.StatusServico, typeof(NF3eStatusServico))]
    [DataRow(ServicoNF3e.RecepcaoEvento, typeof(NF3eRecepcaoEvento))]
    public void DadoServicoQuandoCriadoPelaFabricaEntaoDevolveClienteCorrespondente(ServicoNF3e servico, Type esperado)
    {
        // Arrange
        var fabrica = new NF3eWsdlFactory();

        // Act
        var cliente = fabrica.Criar(servico, Configuracao());

        // Assert
        Assert.IsInstanceOfType(cliente, esperado);
    }
}
