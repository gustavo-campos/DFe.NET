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
using NFAg.Classes.Flags;

namespace NFAg.Classes.Informacoes
{
    /// <summary>#85 - gTarif - Grupo de tarifas por período (MOC Anexo I 1.00l, §3).</summary>
    [Serializable]
    public class GTarifNFAg
    {
        /// <summary>dIniTarif - Data de início da aplicação da tarifa no período de faturamento (AAAA-MM-DD)</summary>
        [XmlIgnore]
        public DateTime dIniTarif { get; set; }

        /// <summary>Proxy de serialização de <see cref="dIniTarif"/>.</summary>
        [XmlElement("dIniTarif")]
        public string ProxydIniTarif
        {
            get { return dIniTarif.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            set { dIniTarif = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>dFimTarif - Data de fim da aplicação da tarifa no período de faturamento (AAAA-MM-DD; opcional)</summary>
        [XmlIgnore]
        public DateTime? dFimTarif { get; set; }

        /// <summary>Proxy de serialização de <see cref="dFimTarif"/>.</summary>
        [XmlElement("dFimTarif")]
        public string ProxydFimTarif
        {
            get { return dFimTarif.HasValue ? dFimTarif.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null; }
            set { dFimTarif = string.IsNullOrWhiteSpace(value) ? (DateTime?)null : DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>nAto - Número do ato (4 caracteres)</summary>
        [XmlElement("nAto")]
        public string nAto { get; set; }

        /// <summary>anoAto - Ano do ato (AAAA)</summary>
        [XmlElement("anoAto")]
        public string anoAto { get; set; }

        /// <summary>tpFaixaCons - Faixa prevista de consumo: 1 - Mínimo; 2 - Médio; 3 - Máximo (opcional)</summary>
        [XmlElement("tpFaixaCons")]
        public FaixaConsumoNFAg? tpFaixaCons { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="tpFaixaCons"/> deve ser serializado.</summary>
        public bool tpFaixaConsSpecified { get { return tpFaixaCons.HasValue; } }
    }
}
