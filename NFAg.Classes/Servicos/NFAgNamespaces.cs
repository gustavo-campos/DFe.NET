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

namespace NFAg.Classes.Servicos
{
    /// <summary>
    /// Constantes de namespace XML, versão do leiaute e dos webservices SOAP 1.2 da NFAg.
    /// <para>Fontes: MOC NFAg Visão Geral 1.00l, §3.2.2 (área de dados <c>nfagDadosMsg</c> e resultado <c>nfagResultMsg</c>),
    /// §3.4.1 (compactação somente na recepção) e capítulo 4 (serviços); WSDLs publicados pela SVRS, único autorizador
    /// (ex.: https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgRecepcao/NFAgRecepcao.asmx?wsdl, conferidos em 21/12/2026), que usam o
    /// namespace <c>http://www.portalfiscal.inf.br/nfag/wsdl/&lt;Servico&gt;</c> e a soapAction <c>{namespace}/{operacao}</c>.</para>
    /// </summary>
    public static class NFAgNamespaces
    {
        /// <summary>Namespace XML dos documentos e mensagens da NFAg (targetNamespace dos XSDs PL_NFAg_NT2026.004 RTC_1.02).</summary>
        public const string Xml = "http://www.portalfiscal.inf.br/nfag";

        /// <summary>Namespace XML da assinatura digital (ds:Signature).</summary>
        public const string XmlDsig = "http://www.w3.org/2000/09/xmldsig#";

        /// <summary>Versão do leiaute da NFAg e das mensagens dos webservices (TVerNFAg, TVerConsSitNFAg, TVerConsStat, TVerEvento).</summary>
        public const string VersaoLeiaute = "1.00";

        /// <summary>Nome do elemento da área de dados (Body) da requisição SOAP (MOC Visão Geral 1.00l, §3.2.2; WSDL SVRS).</summary>
        public const string ElementoDadosMsg = "nfagDadosMsg";

        /// <summary>Nome do elemento de resultado no Body da resposta SOAP (MOC Visão Geral 1.00l, §3.2.2; WSDL SVRS).</summary>
        public const string ElementoResultMsg = "nfagResultMsg";

        /// <summary>Namespace WSDL do serviço NFAgRecepcao (recepção síncrona, MOC Visão Geral 1.00l, §4; área de dados compactada em GZip + Base64, §3.4.1).</summary>
        public const string WsdlRecepcao = "http://www.portalfiscal.inf.br/nfag/wsdl/NFAgRecepcao";

        /// <summary>Método (operação) do serviço NFAgRecepcao.</summary>
        public const string MetodoRecepcao = "nfagRecepcao";

        /// <summary>SOAPAction da operação nfagRecepcao.</summary>
        public const string SoapActionRecepcao = WsdlRecepcao + "/" + MetodoRecepcao;

        /// <summary>Namespace WSDL do serviço NFAgConsulta (consulta da situação, MOC Visão Geral 1.00l, §4; XML sem compactação).</summary>
        public const string WsdlConsulta = "http://www.portalfiscal.inf.br/nfag/wsdl/NFAgConsulta";

        /// <summary>Método (operação) do serviço NFAgConsulta.</summary>
        public const string MetodoConsulta = "nfagConsultaNF";

        /// <summary>SOAPAction da operação nfagConsultaNF.</summary>
        public const string SoapActionConsulta = WsdlConsulta + "/" + MetodoConsulta;

        /// <summary>Namespace WSDL do serviço NFAgStatusServico (MOC Visão Geral 1.00l, §4; XML sem compactação).</summary>
        public const string WsdlStatusServico = "http://www.portalfiscal.inf.br/nfag/wsdl/NFAgStatusServico";

        /// <summary>Método (operação) do serviço NFAgStatusServico.</summary>
        public const string MetodoStatusServico = "nfagStatusServicoNF";

        /// <summary>SOAPAction da operação nfagStatusServicoNF.</summary>
        public const string SoapActionStatusServico = WsdlStatusServico + "/" + MetodoStatusServico;

        /// <summary>Namespace WSDL do serviço NFAgRecepcaoEvento (MOC Visão Geral 1.00l, §5; XML sem compactação).</summary>
        public const string WsdlRecepcaoEvento = "http://www.portalfiscal.inf.br/nfag/wsdl/NFAgRecepcaoEvento";

        /// <summary>Método (operação) do serviço NFAgRecepcaoEvento.</summary>
        public const string MetodoRecepcaoEvento = "nfagRecepcaoEvento";

        /// <summary>SOAPAction da operação nfagRecepcaoEvento.</summary>
        public const string SoapActionRecepcaoEvento = WsdlRecepcaoEvento + "/" + MetodoRecepcaoEvento;
    }
}
