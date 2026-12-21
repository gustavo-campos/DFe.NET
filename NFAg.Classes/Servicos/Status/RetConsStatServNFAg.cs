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
using DFe.Classes.Entidades;
using DFe.Classes.Flags;

namespace NFAg.Classes.Servicos.Status
{
    /// <summary>
    /// ER01 - retConsStatServNFAg - Resultado da Consulta do Status do Serviço NFAg (TRetConsStatServ,
    /// retConsStatServNFAg_v1.00.xsd; MOC Visão Geral 1.00l, cap. 4, Serviço de Consulta Status do Serviço de Autorização).
    /// </summary>
    [Serializable]
    [XmlRoot("retConsStatServNFAg", Namespace = "http://www.portalfiscal.inf.br/nfag")]
    public class RetConsStatServNFAg
    {
        /// <summary>ER02 - versao - Versão do leiaute (TVerConsStat, "1.00").</summary>
        [XmlAttribute("versao")]
        public string versao { get; set; } = "1.00";

        /// <summary>ER03 - tpAmb - Identificação do Ambiente: 1 - Produção / 2 - Homologação.</summary>
        [XmlElement("tpAmb")]
        public TipoAmbiente tpAmb { get; set; }

        /// <summary>ER04 - verAplic - Versão do Aplicativo que processou a consulta (TVerAplic, 1-20).</summary>
        [XmlElement("verAplic")]
        public string verAplic { get; set; }

        /// <summary>ER05 - cStat - Código do status da resposta (TStat).</summary>
        [XmlElement("cStat")]
        public int cStat { get; set; }

        /// <summary>ER06 - xMotivo - Descrição literal do status da resposta (TMotivo, 1-255).</summary>
        [XmlElement("xMotivo")]
        public string xMotivo { get; set; }

        /// <summary>ER07 - cUF - Código da UF que atendeu à solicitação (TCodUfIBGE).</summary>
        [XmlElement("cUF")]
        public Estado cUF { get; set; }

        /// <summary>ER08 - dhRecbto - Data e hora de recebimento do pedido (TDateTimeUTC, AAAA-MM-DDTHH:MM:SS TZD).</summary>
        [XmlIgnore]
        public DateTimeOffset dhRecbto { get; set; }

        /// <summary>Proxy de serialização de <see cref="dhRecbto"/>.</summary>
        [XmlElement("dhRecbto")]
        public string ProxydhRecbto
        {
            get { return dhRecbto.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture); }
            set { dhRecbto = DateTimeOffset.Parse(value, CultureInfo.InvariantCulture); }
        }

        /// <summary>ER09 - tMed - Tempo médio de resposta do serviço (em segundos) dos últimos 5 minutos (1-4 dígitos). Opcional.</summary>
        [XmlElement("tMed")]
        public int? tMed { get; set; }

        /// <summary>Controla a serialização de <see cref="tMed"/> (omitido quando nulo).</summary>
        [XmlIgnore]
        public bool tMedSpecified { get { return tMed.HasValue; } }

        /// <summary>ER10 - dhRetorno - Data e hora previstas para o retorno do Web Service (TDateTimeUTC). Opcional.</summary>
        [XmlIgnore]
        public DateTimeOffset? dhRetorno { get; set; }

        /// <summary>Proxy de serialização de <see cref="dhRetorno"/>.</summary>
        [XmlElement("dhRetorno")]
        public string ProxydhRetorno
        {
            get { return dhRetorno.HasValue ? dhRetorno.Value.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture) : null; }
            set { dhRetorno = string.IsNullOrWhiteSpace(value) ? (DateTimeOffset?)null : DateTimeOffset.Parse(value, CultureInfo.InvariantCulture); }
        }

        /// <summary>ER11 - xObs - Informações adicionais ao contribuinte (1-255). Opcional.</summary>
        [XmlElement("xObs")]
        public string xObs { get; set; }
    }
}
