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
using NF3e.Classes.Flags;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#56 - acessante - Dados do acessante.</summary>
    [Serializable]
    public class AcessanteNF3e
    {
        /// <summary>#57 - idAcesso - Código único de identificação da Unidade Consumidora ou Ponto de Acesso adotado pela distribuidora (1-15)</summary>
        [XmlElement("idAcesso")]
        public string idAcesso { get; set; }

        /// <summary>#58 - idCodCliente - Código de identificação do cliente para a empresa emitente (opcional)</summary>
        [XmlElement("idCodCliente")]
        public string idCodCliente { get; set; }

        /// <summary>#59 - tpAcesso - Tipo de acessante</summary>
        [XmlElement("tpAcesso")]
        public TipoAcessante tpAcesso { get; set; }

        /// <summary>#60 - xNomeUC - Nome da Unidade Consumidora (opcional)</summary>
        [XmlElement("xNomeUC")]
        public string xNomeUC { get; set; }

        /// <summary>#61 - tpClasse - Classe de consumo da Unidade Consumidora (opcional)</summary>
        [XmlElement("tpClasse")]
        public ClasseConsumo? tpClasse { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="tpClasse"/> deve ser serializado.</summary>
        public bool tpClasseSpecified { get { return tpClasse.HasValue; } }

        /// <summary>#62 - tpSubClasse - Subclasse de consumo da Unidade Consumidora (opcional)</summary>
        [XmlElement("tpSubClasse")]
        public SubclasseConsumo? tpSubClasse { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="tpSubClasse"/> deve ser serializado.</summary>
        public bool tpSubClasseSpecified { get { return tpSubClasse.HasValue; } }

        /// <summary>#63 - tpFase - Tipo de ligação</summary>
        [XmlElement("tpFase")]
        public TipoFase tpFase { get; set; }

        /// <summary>#64 - tpGrpTensao - Grupo e Subgrupo de Tensão</summary>
        [XmlElement("tpGrpTensao")]
        public GrupoTensao tpGrpTensao { get; set; }

        /// <summary>#65 - tpModTar - Modalidade Tarifária</summary>
        [XmlElement("tpModTar")]
        public ModalidadeTarifaria tpModTar { get; set; }

        /// <summary>#66 - latGPS - Latitude do ponto geográfico (TLatitude, 6 casas decimais; texto copiado como informado)</summary>
        [XmlElement("latGPS")]
        public string latGPS { get; set; }

        /// <summary>#67 - longGPS - Longitude do ponto geográfico (TLongitude, 6 casas decimais; texto copiado como informado)</summary>
        [XmlElement("longGPS")]
        public string longGPS { get; set; }

        /// <summary>#68 - codRoteiroLeitura - Roteiro da leitura para uso operacional (opcional)</summary>
        [XmlElement("codRoteiroLeitura")]
        public string codRoteiroLeitura { get; set; }
    }
}
