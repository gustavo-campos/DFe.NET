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
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using CTe.CTeOSDocumento.Common;
using DFe.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFAg.Classes.Servicos;
using NFAg.Servicos.Wsdl;
using NFAg.Testes.Comum;
using NFAg.Utils.Extensoes;
using NFAg.Wsdl.Servicos;

namespace NFAg.Testes.Wsdl.Servicos;

/// <summary>
/// Testes de <see cref="NFAgServicoWsdlBase"/> e dos clientes concretos: envelope SOAP 1.2 com
/// <c>nfagDadosMsg</c> (GZip + Base64 só na recepção), namespaces e soapAction por serviço e extração do retorno
/// de <c>nfagResultMsg</c>.
/// </summary>
[TestClass]
public class NFAgServicoWsdlBaseTestes
{
    private const string NamespaceNFAg = "http://www.portalfiscal.inf.br/nfag";

    private static WsdlConfiguracao Configuracao()
    {
        return new WsdlConfiguracao { Url = "https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgRecepcao/NFAgRecepcao.asmx", TimeOut = 1000 };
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
        gerenciador.AddNamespace("soap12", NFAgServicoWsdlBase.NamespaceSoap12);
        gerenciador.AddNamespace("ws", namespaceWsdl);
        return (XmlElement)envelope.SelectSingleNode("/soap12:Envelope/soap12:Body/ws:nfagDadosMsg", gerenciador)!;
    }

    [TestMethod("Dado cada cliente SOAP, quando lidos namespace, operação e soapAction, então seguem os WSDLs da NFAg")]
    [DataRow(typeof(NFAgRecepcao), "NFAgRecepcao", "nfagRecepcao", true)]
    [DataRow(typeof(NFAgConsulta), "NFAgConsulta", "nfagConsultaNF", false)]
    [DataRow(typeof(NFAgStatusServico), "NFAgStatusServico", "nfagStatusServicoNF", false)]
    [DataRow(typeof(NFAgRecepcaoEvento), "NFAgRecepcaoEvento", "nfagRecepcaoEvento", false)]
    public void DadoClienteQuandoLidosNamespaceESoapActionEntaoSeguemWsdl(Type tipo, string servico, string operacao, bool compacta)
    {
        // Arrange
        var cliente = (NFAgServicoWsdlBase)Activator.CreateInstance(tipo, Configuracao())!;

        // Act
        var namespaceWsdl = cliente.NamespaceWsdl;
        var soapAction = cliente.SoapAction;

        // Assert
        Assert.AreEqual(servico, cliente.NomeServico);
        Assert.AreEqual(operacao, cliente.NomeOperacao);
        Assert.AreEqual(compacta, cliente.CompactarMensagem);
        Assert.AreEqual("http://www.portalfiscal.inf.br/nfag/wsdl/" + servico, namespaceWsdl);
        Assert.AreEqual("http://www.portalfiscal.inf.br/nfag/wsdl/" + servico + "/" + operacao, soapAction);
        Assert.AreEqual(Configuracao().Url, cliente.Url);
    }

    [TestMethod("Dado um contrato SOAP próprio (ex.: servidor simulado), quando montado o envelope da recepção, então namespace e soapAction usam os nomes informados")]
    public void DadoContratoProprioQuandoMontadoEnvelopeEntaoNamespaceDoContrato()
    {
        // Arrange
        var cliente = new NFAgRecepcao(Configuracao(), "NFAgRecepcaoSimulada", "nfagRecepcaoSimulada");
        var xml = NFAgDadosTeste.Preparar(NFAgDadosTeste.Base()).ObterXmlString();

        // Act
        var envelope = cliente.MontarEnvelope(Carregar(xml));

        // Assert
        Assert.AreEqual("http://www.portalfiscal.inf.br/nfag/wsdl/NFAgRecepcaoSimulada", cliente.NamespaceWsdl);
        Assert.AreEqual("http://www.portalfiscal.inf.br/nfag/wsdl/NFAgRecepcaoSimulada/nfagRecepcaoSimulada", cliente.SoapAction);
        Assert.IsNotNull(DadosMsg(envelope, "http://www.portalfiscal.inf.br/nfag/wsdl/NFAgRecepcaoSimulada"), envelope.OuterXml);
        Assert.IsTrue(cliente.CompactarMensagem);
    }

    [TestMethod("Dado um contrato com nomes em outra grafia, quando lida a soapAction, então usa o serviço e a operação informados")]
    [DataRow(typeof(NFAgRecepcao), "NFAgRecepcao", "NFAgRecepcao")]
    [DataRow(typeof(NFAgConsulta), "NFAgConsulta", "NFAgConsultaNF")]
    [DataRow(typeof(NFAgStatusServico), "NFAgStatusServico", "NFAgStatusServicoNF")]
    [DataRow(typeof(NFAgRecepcaoEvento), "NFAgRecepcaoEvento", "NFAgRecepcaoEvento")]
    public void DadoContratoComOutraGrafiaQuandoLidaSoapActionEntaoUsaNomesInformados(Type tipo, string servico, string operacao)
    {
        // Arrange
        var cliente = (NFAgServicoWsdlBase)Activator.CreateInstance(tipo, Configuracao(), servico, operacao)!;

        // Act
        var soapAction = cliente.SoapAction;

        // Assert
        Assert.AreEqual("http://www.portalfiscal.inf.br/nfag/wsdl/" + servico + "/" + operacao, soapAction);
    }

    [TestMethod("Dado um contrato com nome vazio, quando criado, então lança ArgumentException")]
    [DataRow("", "nfagRecepcao")]
    [DataRow("NFAgRecepcao", " ")]
    public void DadoContratoVazioQuandoCriadoEntaoLancaExcecao(string servico, string operacao)
    {
        Assert.ThrowsException<ArgumentException>(() => new ContratoSoapNFAg(servico, operacao));
    }

    [TestMethod("Dada uma NFAg assinada, quando montado o envelope da recepção, então nfagDadosMsg é Base64 de GZip que descompacta no XML original")]
    public void DadaNFAgQuandoMontadoEnvelopeDaRecepcaoEntaoBase64DeGzip()
    {
        // Arrange
        var xml = NFAgDadosTeste.Preparar(NFAgDadosTeste.Base()).ObterXmlString();
        var cliente = new NFAgRecepcao(Configuracao());

        // Act
        var envelope = cliente.MontarEnvelope(Carregar(xml));

        // Assert
        Assert.AreEqual("Envelope", envelope.DocumentElement!.LocalName);
        Assert.AreEqual(NFAgServicoWsdlBase.NamespaceSoap12, envelope.DocumentElement.NamespaceURI);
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
        var xml = NFAgDadosTeste.Preparar(NFAgDadosTeste.Base()).ObterXmlString();
        var elemento = Carregar(xml).DocumentElement!;
        var cliente = new NFAgRecepcao(Configuracao());

        // Act
        var envelope = cliente.MontarEnvelope(elemento);

        // Assert
        Assert.AreEqual(xml, Compressao.Unzip(Convert.FromBase64String(DadosMsg(envelope, cliente.NamespaceWsdl).InnerText)));
    }

    [TestMethod("Dados os serviços sem compactação, quando montado o envelope, então a mensagem vai como XML filho de nfagDadosMsg")]
    [DataRow(typeof(NFAgConsulta), "<consSitNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><tpAmb>2</tpAmb><xServ>CONSULTAR</xServ><chNFAg>43261212345678000190750010000000011000000017</chNFAg></consSitNFAg>")]
    [DataRow(typeof(NFAgStatusServico), "<consStatServNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><tpAmb>2</tpAmb><xServ>STATUS</xServ></consStatServNFAg>")]
    [DataRow(typeof(NFAgRecepcaoEvento), null)]
    public void DadosServicosSemCompactacaoQuandoMontadoEnvelopeEntaoXmlFilho(Type tipo, string? xml)
    {
        // Arrange
        xml ??= EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var cliente = (NFAgServicoWsdlBase)Activator.CreateInstance(tipo, Configuracao())!;

        // Act
        var envelope = cliente.MontarEnvelope(Carregar(xml));

        // Assert
        var dados = DadosMsg(envelope, cliente.NamespaceWsdl);
        Assert.IsNotNull(dados, envelope.OuterXml);
        var filhos = dados.ChildNodes.Cast<XmlNode>().Where(n => n.NodeType == XmlNodeType.Element).ToList();
        Assert.AreEqual(1, filhos.Count);
        Assert.AreEqual(NamespaceNFAg, filhos[0].NamespaceURI);
        Assert.AreEqual(Carregar(xml).DocumentElement!.LocalName, filhos[0].LocalName);
        Assert.AreEqual(xml, filhos[0].OuterXml);
    }

    [TestMethod("Dado um evento assinado, quando montado o envelope da recepção de evento, então a assinatura continua verificável dentro do envelope")]
    public void DadoEventoAssinadoQuandoMontadoEnvelopeEntaoAssinaturaVerificavel()
    {
        // Arrange
        var xml = EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var cliente = new NFAgRecepcaoEvento(Configuracao());

        // Act
        var envelope = cliente.MontarEnvelope(Carregar(xml));

        // Assert
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(DadosMsg(envelope, cliente.NamespaceWsdl).FirstChild!.OuterXml));
    }

    [TestMethod("Dada uma mensagem nula ou vazia, quando montado o envelope, então lança exceção de argumento")]
    public void DadaMensagemNulaOuVaziaQuandoMontadoEnvelopeEntaoLanca()
    {
        // Arrange
        var cliente = new NFAgStatusServico(Configuracao());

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
        Assert.ThrowsException<ArgumentNullException>(() => new NFAgConsulta(null!));
        Assert.ThrowsException<ArgumentException>(() => new NFAgConsulta(semUrl));
    }

    [TestMethod("Dado um protNFAg assinado com espaços entre os elementos do infProt, quando extraído o retorno, então os espaços e a assinatura da SEFAZ são preservados")]
    public void DadoProtocoloAssinadoComEspacosQuandoExtraidoEntaoAssinaturaConfere()
    {
        // Arrange: infProt com quebras de linha e indentação, assinado como a SEFAZ assina (enveloped + C14N).
        var prot = new XmlDocument { PreserveWhitespace = true };
        prot.LoadXml("<protNFAg xmlns=\"" + NamespaceNFAg + "\" versao=\"1.00\">\n  <infProt Id=\"NFAG43261212345678000190750010000000011000000017\">\n    <tpAmb>2</tpAmb>\n    <cStat>100</cStat>\n  </infProt>\n</protNFAg>");
        var assinado = new SignedXml(prot) { SigningKey = CertificadoTeste.Certificado.GetRSAPrivateKey() };
        var referencia = new Reference("#NFAG43261212345678000190750010000000011000000017");
        referencia.AddTransform(new XmlDsigEnvelopedSignatureTransform());
        referencia.AddTransform(new XmlDsigC14NTransform());
        assinado.AddReference(referencia);
        assinado.ComputeSignature();
        prot.DocumentElement!.AppendChild(prot.ImportNode(assinado.GetXml(), true));
        var resposta = "<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body>"
                     + "<nfagResultMsg xmlns=\"http://www.portalfiscal.inf.br/nfag/wsdl/NFAgRecepcao\">\n  " + prot.DocumentElement.OuterXml + "\n</nfagResultMsg></soap:Body></soap:Envelope>";

        // Act
        var retorno = NFAgServicoWsdlBase.ExtrairRetorno(resposta);

        // Assert
        StringAssert.Contains(retorno.OuterXml, "\n    <tpAmb>2</tpAmb>");
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(retorno.OuterXml), "A assinatura do infProt deve continuar válida depois da extração.");
    }

    [TestMethod("Dada uma resposta SOAP com nfagResultMsg, quando extraído o retorno, então devolve o primeiro elemento filho")]
    public void DadaRespostaComResultMsgQuandoExtraidoEntaoDevolvePrimeiroElemento()
    {
        // Arrange
        var resposta = "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body>"
                     + "<nfagResultMsg xmlns=\"http://www.portalfiscal.inf.br/nfag/wsdl/NFAgStatusServico\">\r\n  <!-- comentario -->"
                     + RetornosSefazTeste.StatusServicoComRetorno + "</nfagResultMsg></soap:Body></soap:Envelope>";

        // Act
        var retorno = NFAgServicoWsdlBase.ExtrairRetorno(resposta);

        // Assert
        Assert.AreEqual("retConsStatServNFAg", retorno.LocalName);
        Assert.AreEqual(NamespaceNFAg, retorno.NamespaceURI);
        Assert.AreEqual(RetornosSefazTeste.StatusServicoComRetorno, retorno.OuterXml);
    }

    [TestMethod("Dada uma resposta SOAP com a grafia do MOC (NFAgResultMsg e namespace .../NFAg/wsdl/...), quando extraído o retorno, então devolve o elemento de retorno")]
    [DataRow("NFAgResultMsg", "http://www.portalfiscal.inf.br/NFAg/wsdl/NFAgStatusServico")]
    [DataRow("NFAGRESULTMSG", "http://www.portalfiscal.inf.br/nfag/wsdl/NFAgStatusServico")]
    [DataRow("nfagResultMsg", "http://www.portalfiscal.inf.br/NFAg/wsdl/NFAgStatusServico")]
    public void DadaRespostaComGrafiaDoMocQuandoExtraidoEntaoDevolveRetorno(string elemento, string namespaceWsdl)
    {
        // Arrange
        var resposta = "<?xml version=\"1.0\" encoding=\"utf-8\"?><env:Envelope xmlns:env=\"http://www.w3.org/2003/05/soap-envelope\"><env:Header/><env:Body>"
                     + "<" + elemento + " xmlns=\"" + namespaceWsdl + "\">" + RetornosSefazTeste.StatusServicoComRetorno + "</" + elemento + "></env:Body></env:Envelope>";

        // Act
        var retorno = NFAgServicoWsdlBase.ExtrairRetorno(resposta);

        // Assert
        Assert.AreEqual("retConsStatServNFAg", retorno.LocalName);
        Assert.AreEqual(NamespaceNFAg, retorno.NamespaceURI);
        Assert.AreEqual(RetornosSefazTeste.StatusServicoComRetorno, retorno.OuterXml);
    }

    [TestMethod("Dada uma resposta com o invólucro {operação}Result do WSDL em vez de nfagResultMsg, quando extraído o retorno, então devolve o elemento de retorno")]
    [DataRow("<env:Envelope xmlns:env=\"http://www.w3.org/2003/05/soap-envelope\"><env:Header/><env:Body><nfagStatusServicoNFResult xmlns=\"http://www.portalfiscal.inf.br/nfag/wsdl/NFAgStatusServico\"><retConsStatServNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>RS1</verAplic><cStat>107</cStat><xMotivo>Serviço em Operação</xMotivo><cUF>43</cUF><dhRecbto>2026-12-15T09:35:12-03:00</dhRecbto></retConsStatServNFAg></nfagStatusServicoNFResult></env:Body></env:Envelope>", "retConsStatServNFAg", "107")]
    [DataRow("<env:Envelope xmlns:env=\"http://www.w3.org/2003/05/soap-envelope\"><env:Body><nfagConsultaNFResult xmlns=\"http://www.portalfiscal.inf.br/nfag/wsdl/NFAgConsulta\"><retConsSitNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>RS1</verAplic><cStat>217</cStat><xMotivo>Rejeição: NFAg não consta na base de dados da SEFAZ</xMotivo><cUF>43</cUF></retConsSitNFAg></nfagConsultaNFResult></env:Body></env:Envelope>", "retConsSitNFAg", "217")]
    public void DadaRespostaComInvolucroResultQuandoExtraidoEntaoDevolveRetorno(string resposta, string elemento, string cStat)
    {
        // Act
        var retorno = NFAgServicoWsdlBase.ExtrairRetorno(resposta);

        // Assert
        Assert.AreEqual(elemento, retorno.LocalName);
        Assert.AreEqual(NamespaceNFAg, retorno.NamespaceURI);
        Assert.AreEqual(cStat, retorno["cStat", NamespaceNFAg]!.InnerText);
    }

    [TestMethod("Dada uma resposta SOAP sem invólucro, com o retorno direto no Body, quando extraído, então devolve o retorno")]
    public void DadaRespostaComRetornoDiretoNoBodyQuandoExtraidoEntaoDevolveRetorno()
    {
        // Arrange
        var resposta = "<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body>" + RetornosSefazTeste.StatusServicoComRetorno + "</soap:Body></soap:Envelope>";

        // Act
        var retorno = NFAgServicoWsdlBase.ExtrairRetorno(resposta);

        // Assert
        Assert.AreEqual(RetornosSefazTeste.StatusServicoComRetorno, retorno.OuterXml);
    }

    [TestMethod("Dada uma resposta SOAP sem nfagResultMsg ou sem elemento de retorno, quando extraído, então lança InvalidOperationException com mensagem clara")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><soap:Fault><soap:Reason>erro</soap:Reason></soap:Fault></soap:Body></soap:Envelope>")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><nfagResultMsg xmlns=\"http://www.portalfiscal.inf.br/nfag/wsdl/NFAgRecepcao\">H4sIAAAA</nfagResultMsg></soap:Body></soap:Envelope>")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><nfagResultMsg xmlns=\"http://www.portalfiscal.inf.br/nfag/wsdl/NFAgRecepcao\"/></soap:Body></soap:Envelope>")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><nfagRecepcaoResult xmlns=\"http://www.portalfiscal.inf.br/nfag/wsdl/NFAgRecepcao\"/></soap:Body></soap:Envelope>")]
    [DataRow("<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body/></soap:Envelope>")]
    public void DadaRespostaSemRetornoQuandoExtraidoEntaoLancaComMensagemClara(string resposta)
    {
        // Arrange / Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => NFAgServicoWsdlBase.ExtrairRetorno(resposta));

        // Assert
        StringAssert.Contains(excecao.Message, "nfagResultMsg");
        StringAssert.Contains(excecao.Message, resposta);
    }

    [TestMethod("Dado cada serviço, quando criado o cliente pela fábrica padrão, então devolve o cliente SOAP correspondente")]
    [DataRow(ServicoNFAg.Recepcao, typeof(NFAgRecepcao))]
    [DataRow(ServicoNFAg.Consulta, typeof(NFAgConsulta))]
    [DataRow(ServicoNFAg.StatusServico, typeof(NFAgStatusServico))]
    [DataRow(ServicoNFAg.RecepcaoEvento, typeof(NFAgRecepcaoEvento))]
    public void DadoServicoQuandoCriadoPelaFabricaEntaoDevolveClienteCorrespondente(ServicoNFAg servico, Type esperado)
    {
        // Arrange
        var fabrica = new NFAgWsdlFactory();

        // Act
        var cliente = fabrica.Criar(servico, Configuracao());

        // Assert
        Assert.IsInstanceOfType(cliente, esperado);
    }
}
