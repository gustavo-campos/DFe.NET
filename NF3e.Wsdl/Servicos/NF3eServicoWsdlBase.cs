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
using System.Threading.Tasks;
using System.Xml;
using CTe.CTeOSDocumento.Common;
using CTe.CTeOSDocumento.Soap;
using DFe.Wsdl.Common;
using DFe.Utils;

namespace NF3e.Wsdl.Servicos
{
    /// <summary>
    /// Base dos clientes SOAP 1.2 dos webservices da NF3e.
    /// </summary>
    /// <remarks>
    /// <para>Padrão das mensagens conforme o MOC da NF3e, Visão Geral, §3.4, com a grafia da área de
    /// dados <c>nf3eDadosMsg</c>. Namespace e soapAction padrão conferidos nos WSDLs publicados pela SVRS (pasta
    /// <c>Wsdl</c> deste projeto); MG, PR e MT publicam outros nomes, informados pelo construtor (ver <c>EnderecadorNF3e</c>).</para>
    /// <list type="bullet">
    /// <item><description>O SOAP Header não é informado.</description></item>
    /// <item><description>Recepção: o XML é compactado em GZip e convertido para Base64.</description></item>
    /// <item><description>Consulta, Recepção de Eventos e Status: o XML vai sem compactação.</description></item>
    /// </list>
    /// <para>O envio passa por <see cref="SoapUtils"/>, ou seja, pelo <see cref="IRequestSefaz"/> configurado em
    /// <see cref="ConfiguracaoServicoWSDL"/>, e a URL passa por <see cref="ConfiguracaoServicoWSDL.ResolverUrl"/>,
    /// o que permite redirecionar os serviços para um servidor simulado (ex.: WireMock).</para>
    /// </remarks>
    public abstract class NF3eServicoWsdlBase : INF3eServicoWsdl
    {
        /// <summary>Namespace do envelope SOAP 1.2.</summary>
        public const string NamespaceSoap12 = "http://www.w3.org/2003/05/soap-envelope";

        /// <summary>Prefixo comum dos namespaces dos WSDLs da NF3e.</summary>
        public const string PrefixoNamespaceWsdl = "http://www.portalfiscal.inf.br/nf3e/wsdl/";

        /// <summary>Nome do elemento da área de dados da requisição (NT 2023.001 v1.01, §4).</summary>
        public const string ElementoDadosMsg = "nf3eDadosMsg";

        /// <summary>Nome do elemento de resultado devolvido pelo webservice.</summary>
        public const string ElementoResultMsg = "nf3eResultMsg";

        private readonly WsdlConfiguracao _configuracao;
        private readonly string _nomeServico;
        private readonly string _nomeOperacao;

        /// <summary>
        /// Cria o cliente com a configuração de URL, certificado e tempo limite.
        /// </summary>
        /// <param name="configuracao">Configuração do webservice (URL, certificado digital e timeout em milissegundos).</param>
        protected NF3eServicoWsdlBase(WsdlConfiguracao configuracao) : this(configuracao, null, null)
        {
        }

        /// <summary>
        /// Cria o cliente com a configuração de URL, certificado e tempo limite e com o namespace e a soapAction do
        /// autorizador.
        /// </summary>
        /// <param name="configuracao">Configuração do webservice (URL, certificado digital e timeout em milissegundos).</param>
        /// <param name="nomeServico">Nome do serviço no namespace do WSDL do autorizador; <c>null</c> ou vazio usa <see cref="NomeServicoPadrao"/>.</param>
        /// <param name="nomeOperacao">Nome da operação na soapAction do autorizador; <c>null</c> ou vazio usa <see cref="NomeOperacaoPadrao"/>.</param>
        protected NF3eServicoWsdlBase(WsdlConfiguracao configuracao, string nomeServico, string nomeOperacao)
        {
            if (configuracao == null) throw new ArgumentNullException(nameof(configuracao));
            if (string.IsNullOrWhiteSpace(configuracao.Url)) throw new ArgumentException("A URL do webservice da NF3e deve ser informada.", nameof(configuracao));
            _configuracao = configuracao;
            _nomeServico = nomeServico;
            _nomeOperacao = nomeOperacao;
        }

        /// <summary>Nome do webservice no WSDL da SVRS, ex.: <c>NF3eRecepcaoSinc</c>.</summary>
        protected abstract string NomeServicoPadrao { get; }

        /// <summary>Nome da operação no WSDL da SVRS, ex.: <c>nf3eRecepcao</c>.</summary>
        protected abstract string NomeOperacaoPadrao { get; }

        /// <summary>Nome do webservice, ex.: <c>NF3eRecepcaoSinc</c> (MT: <c>NF3eRecepcao</c>). Compõe o namespace do WSDL.</summary>
        public string NomeServico { get { return string.IsNullOrWhiteSpace(_nomeServico) ? NomeServicoPadrao : _nomeServico; } }

        /// <summary>Nome da operação (método) do WSDL, ex.: <c>nf3eRecepcao</c> (MG e PR: <c>NF3eRecepcao</c>). Compõe a soapAction.</summary>
        public string NomeOperacao { get { return string.IsNullOrWhiteSpace(_nomeOperacao) ? NomeOperacaoPadrao : _nomeOperacao; } }

        /// <summary>Indica se a área de dados é compactada (GZip + Base64). Somente a recepção compacta.</summary>
        public abstract bool CompactarMensagem { get; }

        /// <summary>Namespace do WSDL do serviço: <c>http://www.portalfiscal.inf.br/nf3e/wsdl/{NomeServico}</c>.</summary>
        public string NamespaceWsdl { get { return PrefixoNamespaceWsdl + NomeServico; } }

        /// <summary>soapAction da operação: <c>{NamespaceWsdl}/{NomeOperacao}</c>.</summary>
        public string SoapAction { get { return NamespaceWsdl + "/" + NomeOperacao; } }

        /// <summary>URL configurada do webservice (antes de qualquer redirecionamento).</summary>
        public string Url { get { return _configuracao.Url; } }

        /// <inheritdoc />
        public XmlNode Executar(XmlNode dadosMsg)
        {
            var envelope = MontarEnvelope(dadosMsg);
            var resposta = new SoapUtils().SendRequest(envelope, _configuracao.CertificadoDigital, _configuracao.Url, _configuracao.TimeOut, actionUrn: SoapAction);
            return ExtrairRetorno(resposta);
        }

        /// <inheritdoc />
        public async Task<XmlNode> ExecutarAsync(XmlNode dadosMsg)
        {
            var envelope = MontarEnvelope(dadosMsg);
            var resposta = await new SoapUtils().SendRequestAsync(envelope, _configuracao.CertificadoDigital, _configuracao.Url, _configuracao.TimeOut, actionUrn: SoapAction).ConfigureAwait(false);
            return ExtrairRetorno(resposta);
        }

        /// <summary>
        /// Monta o envelope SOAP 1.2 com a área de dados <c>nf3eDadosMsg</c> no namespace do WSDL do serviço.
        /// </summary>
        /// <param name="dadosMsg">XML da mensagem (ex.: o elemento <c>NF3e</c> assinado, <c>consSitNF3e</c>, <c>eventoNF3e</c>).</param>
        /// <returns>O envelope pronto para envio.</returns>
        public XmlDocument MontarEnvelope(XmlNode dadosMsg)
        {
            if (dadosMsg == null) throw new ArgumentNullException(nameof(dadosMsg));

            var documento = new XmlDocument();
            documento.AppendChild(documento.CreateXmlDeclaration("1.0", "utf-8", null));

            var envelope = documento.CreateElement("soap12", "Envelope", NamespaceSoap12);
            envelope.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
            envelope.SetAttribute("xmlns:xsd", "http://www.w3.org/2001/XMLSchema");
            documento.AppendChild(envelope);

            var body = documento.CreateElement("soap12", "Body", NamespaceSoap12);
            envelope.AppendChild(body);

            var dados = documento.CreateElement(ElementoDadosMsg, NamespaceWsdl);
            body.AppendChild(dados);

            var elementoMensagem = dadosMsg is XmlDocument xmlDocument ? xmlDocument.DocumentElement : dadosMsg;
            if (elementoMensagem == null) throw new ArgumentException("A mensagem da NF3e está vazia.", nameof(dadosMsg));

            if (CompactarMensagem)
                dados.InnerText = Convert.ToBase64String(Compressao.Zip(elementoMensagem.OuterXml));
            else
                dados.AppendChild(documento.ImportNode(elementoMensagem, true));

            return documento;
        }

        /// <summary>
        /// Extrai, da resposta SOAP, o primeiro elemento dentro de <c>nf3eResultMsg</c>
        /// (ex.: <c>retNF3e</c>, <c>retConsSitNF3e</c>).
        /// </summary>
        /// <remarks>
        /// <para>O nome do elemento é comparado sem diferenciar maiúsculas e sem considerar o namespace: os WSDLs da SVRS
        /// usam <c>nf3eResultMsg</c> (namespace <c>.../nf3e/wsdl/...</c>), e alguns autorizadores (MG, MS, MT, PR) podem
        /// responder <c>NF3eResultMsg</c> (namespace <c>.../NF3e/wsdl/...</c>). Assim essa grafia
        /// também é aceita.</para>
        /// <para>Sem <c>nf3eResultMsg</c>, vale o primeiro elemento do SOAP Body; quando ele é um invólucro do WSDL
        /// (namespace <c>http://www.portalfiscal.inf.br/nf3e/wsdl/...</c>), o retorno é o primeiro elemento dentro dele.
        /// A homologação do PR responde assim (conferido em 21/12/2026): <c>nf3eStatusServicoNFResult</c> no status
        /// e <c>nf3eRecepcaoLoteResult</c> na consulta, ambos com o retorno da NF3e dentro. Um SOAP Fault não é
        /// retorno e lança a exceção.</para>
        /// </remarks>
        /// <param name="respostaSoap">Texto da resposta SOAP.</param>
        /// <returns>O elemento de retorno.</returns>
        /// <exception cref="InvalidOperationException">Quando a resposta não contém <c>nf3eResultMsg</c> com um elemento de retorno.</exception>
        public static XmlNode ExtrairRetorno(string respostaSoap)
        {
            var documento = new XmlDocument();
            documento.LoadXml(respostaSoap);

            foreach (XmlNode resultado in documento.GetElementsByTagName("*"))
            {
                if (!string.Equals(resultado.LocalName, ElementoResultMsg, StringComparison.OrdinalIgnoreCase))
                    continue;

                foreach (XmlNode filho in resultado.ChildNodes)
                {
                    if (filho.NodeType == XmlNodeType.Element)
                        return filho;
                }
                break;
            }

            var corpo = PrimeiroFilho(documento.DocumentElement, "Body");
            var retorno = corpo != null ? PrimeiroElemento(corpo) : null;
            if (retorno != null && retorno.NamespaceURI.StartsWith(PrefixoNamespaceWsdl, StringComparison.OrdinalIgnoreCase))
                retorno = PrimeiroElemento(retorno);
            if (retorno != null && !string.Equals(retorno.LocalName, "Fault", StringComparison.Ordinal))
                return retorno;

            throw new InvalidOperationException("A resposta do webservice da NF3e não contém o elemento " + ElementoResultMsg + " com um retorno. Resposta: " + respostaSoap);
        }

        private static XmlNode PrimeiroFilho(XmlNode pai, string nomeLocal)
        {
            if (pai == null) return null;
            foreach (XmlNode filho in pai.ChildNodes)
            {
                if (filho.NodeType == XmlNodeType.Element && filho.LocalName == nomeLocal && filho.NamespaceURI == NamespaceSoap12)
                    return filho;
            }
            return null;
        }

        private static XmlNode PrimeiroElemento(XmlNode pai)
        {
            foreach (XmlNode filho in pai.ChildNodes)
            {
                if (filho.NodeType == XmlNodeType.Element)
                    return filho;
            }
            return null;
        }
    }
}
