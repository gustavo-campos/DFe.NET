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
using System.Globalization;
using System.Xml.Serialization;

namespace NFCom.Classes.Servicos.Evento
{
    /// <summary>
    /// procEventoNFCom - Pedido de Registro de Evento de NFCom processado: evento + retorno (TProcEvento, procEventoNFCom_v1.00.xsd).
    /// <para>O MOC Visão Geral 1.00a não numera os campos deste leiaute; descrições tiradas do XSD.</para>
    /// </summary>
    [Serializable]
    [XmlRoot("procEventoNFCom", Namespace = "http://www.portalfiscal.inf.br/nfcom")]
    public class ProcEventoNFCom
    {
        /// <summary>versao - Versão do leiaute (TVerEvento, "1.00"). Obrigatório.</summary>
        [XmlAttribute("versao")]
        public string versao { get; set; } = "1.00";

        /// <summary>ipTransmissor - IP do transmissor do documento fiscal para o ambiente autorizador (TIPv4). Opcional.</summary>
        [XmlAttribute("ipTransmissor")]
        public string ipTransmissor { get; set; }

        /// <summary>nPortaCon - Porta de origem utilizada na conexão (de 0 a 65535; pattern <c>[0-9]{1,5}</c>). Opcional.</summary>
        [XmlAttribute("nPortaCon")]
        public string nPortaCon { get; set; }

        /// <summary>dhConexao - Data e Hora da Conexão de Origem (TDateTimeUTC). Opcional.</summary>
        [XmlIgnore]
        public DateTimeOffset? dhConexao { get; set; }

        /// <summary>Proxy de serialização de <see cref="dhConexao"/>.</summary>
        [XmlAttribute("dhConexao")]
        public string ProxydhConexao
        {
            get { return dhConexao.HasValue ? dhConexao.Value.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture) : null; }
            set { dhConexao = string.IsNullOrWhiteSpace(value) ? (DateTimeOffset?)null : DateTimeOffset.Parse(value, CultureInfo.InvariantCulture); }
        }

        /// <summary>eventoNFCom - Pedido de registro do evento (TEvento, ver <see cref="EventoNFCom"/>).</summary>
        [XmlElement("eventoNFCom")]
        public EventoNFCom eventoNFCom { get; set; }

        /// <summary>retEventoNFCom - Retorno do registro do evento (TRetEvento, ver <see cref="RetEventoNFCom"/>).</summary>
        [XmlElement("retEventoNFCom")]
        public RetEventoNFCom retEventoNFCom { get; set; }
    }
}
