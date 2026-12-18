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
using System.Xml.Serialization;
using DFe.Classes.Entidades;
using DFe.Classes.Extensoes;

namespace NF3e.Classes.Informacoes
{
    /// <summary>Endereço da NF3e (TEndeEmi): enderEmit (#24), enderDest (#45) e enderCorresp (#283).</summary>
    [Serializable]
    public class EnderecoNF3e
    {
        /// <summary>#25 - xLgr - Logradouro (2-60)</summary>
        [XmlElement("xLgr")]
        public string xLgr { get; set; }

        /// <summary>#26 - nro - Número (1-60)</summary>
        [XmlElement("nro")]
        public string nro { get; set; }

        /// <summary>#27 - xCpl - Complemento (opcional)</summary>
        [XmlElement("xCpl")]
        public string xCpl { get; set; }

        /// <summary>#28 - xBairro - Bairro (2-60)</summary>
        [XmlElement("xBairro")]
        public string xBairro { get; set; }

        /// <summary>#29 - cMun - Código do município (tabela do IBGE)</summary>
        [XmlElement("cMun")]
        public string cMun { get; set; }

        /// <summary>#30 - xMun - Nome do município (2-60)</summary>
        [XmlElement("xMun")]
        public string xMun { get; set; }

        /// <summary>#31 - CEP - CEP (8 dígitos, informar os zeros não significativos)</summary>
        [XmlElement("CEP")]
        public string CEP { get; set; }

        /// <summary>#32 - UF - Sigla da UF (TUf_sem_EX)</summary>
        [XmlIgnore]
        public Estado UF { get; set; }

        /// <summary>Proxy de serialização de <see cref="UF"/> (sigla da UF).</summary>
        [XmlElement("UF")]
        public string ProxyUF
        {
            get { return UF.GetSiglaUfString(); }
            set { UF = UF.SiglaParaEstado(value); }
        }

        /// <summary>#33 - fone - Telefone (7-12 dígitos; opcional)</summary>
        [XmlElement("fone")]
        public string fone { get; set; }

        /// <summary>#34 - email - Endereço de e-mail (opcional)</summary>
        [XmlElement("email")]
        public string email { get; set; }
    }
}
