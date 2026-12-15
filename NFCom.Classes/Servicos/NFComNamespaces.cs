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

namespace NFCom.Classes.Servicos
{
    /// <summary>
    /// Constantes de namespace XML, versão do leiaute e dos webservices SOAP 1.2 da NFCom.
    /// <para>Fontes: MOC NFCom Visão Geral 1.00a §3.2.2/§3.4.1 e capítulos 4 e 5 (nomes de serviço e métodos);
    /// NT 2023.001 v1.01 item 4 (a área de dados se chama <c>nfcomDadosMsg</c>, e não <c>NFComDadosMsg</c> como no MOC);
    /// WSDLs publicados pela SVRS (ex.: https://nfcom-homologacao.svrs.rs.gov.br/WS/NFComRecepcao/NFComRecepcao.asmx?wsdl),
    /// que usam o namespace <c>http://www.portalfiscal.inf.br/nfcom/wsdl/&lt;Servico&gt;</c> em minúsculas
    /// (o exemplo do MOC §3.4.1 grafa <c>.../NFCom/wsdl/...</c>; vale o WSDL).</para>
    /// </summary>
    public static class NFComNamespaces
    {
        /// <summary>Namespace XML dos documentos e mensagens da NFCom (targetNamespace dos XSDs PL_NFCOM_1.00).</summary>
        public const string Xml = "http://www.portalfiscal.inf.br/nfcom";

        /// <summary>Namespace XML da assinatura digital (ds:Signature).</summary>
        public const string XmlDsig = "http://www.w3.org/2000/09/xmldsig#";

        /// <summary>Versão do leiaute da NFCom e das mensagens dos webservices (TVerNFCom, TVerConsSitNFCom, TVerConsStat, TVerEvento).</summary>
        public const string VersaoLeiaute = "1.00";

        /// <summary>Nome do elemento da área de dados (Body) da requisição SOAP (NT 2023.001 v1.01 item 4; WSDL SVRS).</summary>
        public const string ElementoDadosMsg = "nfcomDadosMsg";

        /// <summary>Nome do elemento de resultado no Body da resposta SOAP (WSDL SVRS; o MOC §3.2.2 grafa <c>NFComResultMsg</c>).</summary>
        public const string ElementoResultMsg = "nfcomResultMsg";

        /// <summary>Namespace WSDL do serviço NFComRecepcao (MOC §4.2; área de dados compactada GZip + Base64).</summary>
        public const string WsdlRecepcao = "http://www.portalfiscal.inf.br/nfcom/wsdl/NFComRecepcao";

        /// <summary>Método (operação) do serviço NFComRecepcao.</summary>
        public const string MetodoRecepcao = "nfcomRecepcao";

        /// <summary>SOAPAction da operação nfcomRecepcao.</summary>
        public const string SoapActionRecepcao = WsdlRecepcao + "/" + MetodoRecepcao;

        /// <summary>Namespace WSDL do serviço NFComConsulta (consulta situação, MOC §4.3; XML sem compactação).</summary>
        public const string WsdlConsulta = "http://www.portalfiscal.inf.br/nfcom/wsdl/NFComConsulta";

        /// <summary>Método (operação) do serviço NFComConsulta.</summary>
        public const string MetodoConsulta = "nfcomConsultaNF";

        /// <summary>SOAPAction da operação nfcomConsultaNF.</summary>
        public const string SoapActionConsulta = WsdlConsulta + "/" + MetodoConsulta;

        /// <summary>Namespace WSDL do serviço NFComStatusServico (MOC §4.4; XML sem compactação).</summary>
        public const string WsdlStatusServico = "http://www.portalfiscal.inf.br/nfcom/wsdl/NFComStatusServico";

        /// <summary>Método (operação) do serviço NFComStatusServico.</summary>
        public const string MetodoStatusServico = "nfcomStatusServicoNF";

        /// <summary>SOAPAction da operação nfcomStatusServicoNF.</summary>
        public const string SoapActionStatusServico = WsdlStatusServico + "/" + MetodoStatusServico;

        /// <summary>Namespace WSDL do serviço NFComRecepcaoEvento (MOC §5; XML sem compactação).</summary>
        public const string WsdlRecepcaoEvento = "http://www.portalfiscal.inf.br/nfcom/wsdl/NFComRecepcaoEvento";

        /// <summary>Método (operação) do serviço NFComRecepcaoEvento.</summary>
        public const string MetodoRecepcaoEvento = "nfcomRecepcaoEvento";

        /// <summary>SOAPAction da operação nfcomRecepcaoEvento.</summary>
        public const string SoapActionRecepcaoEvento = WsdlRecepcaoEvento + "/" + MetodoRecepcaoEvento;
    }
}
