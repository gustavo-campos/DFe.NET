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
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;

namespace NFAg.Classes.Informacoes
{
    /// <summary>#273 - gAgencia - Grupo de informações da agência reguladora (MOC Anexo I 1.00l, §3).</summary>
    [Serializable]
    public class GAgenciaNFAg
    {
        /// <summary>econ - Demonstrativo de economia de água (2-10; opcional)</summary>
        [XmlElement("econ")]
        public string econ { get; set; }

        /// <summary>#275 - econAcumulada - Demonstrativo de economia de água acumulada no período (2-10; opcional)</summary>
        [XmlElement("econAcumulada")]
        public string econAcumulada { get; set; }

        /// <summary>#276 - sPrestador - Selo de segurança do prestador (2-10; opcional)</summary>
        [XmlElement("sPrestador")]
        public string sPrestador { get; set; }

        /// <summary>#277 - dEmissSelo - Data de emissão do selo de segurança do prestador (AAAA-MM-DD; opcional)</summary>
        [XmlIgnore]
        public DateTime? dEmissSelo { get; set; }

        /// <summary>Proxy de serialização de <see cref="dEmissSelo"/>.</summary>
        [XmlElement("dEmissSelo")]
        public string ProxydEmissSelo
        {
            get { return dEmissSelo.HasValue ? dEmissSelo.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null; }
            set { dEmissSelo = string.IsNullOrWhiteSpace(value) ? (DateTime?)null : DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#278 - sRegulador - Selo de segurança do regulador (2-10; opcional)</summary>
        [XmlElement("sRegulador")]
        public string sRegulador { get; set; }

        /// <summary>#279 - nAgenciaAtend - Agência responsável pelo atendimento (2-20)</summary>
        [XmlElement("nAgenciaAtend")]
        public string nAgenciaAtend { get; set; }

        /// <summary>#280 - enderAgenciaAtend - Endereço da agência responsável pelo atendimento (2-200)</summary>
        [XmlElement("enderAgenciaAtend")]
        public string enderAgenciaAtend { get; set; }

        /// <summary>#281 - gHistCons - Histórico de consumo (1-5) (ver <see cref="GHistConsNFAg"/>)</summary>
        [XmlElement("gHistCons")]
        public List<GHistConsNFAg> gHistCons { get; set; }
    }
}
