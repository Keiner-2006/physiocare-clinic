import React from 'react';
import { Page, Text, View, Document, StyleSheet } from "@react-pdf/renderer";

const borderColor = "#2E1065";
const textColor = "#000000";
const mutedTextColor = "#64748B";
const sectionBgColor = "#F8FAFC";

const styles = StyleSheet.create({
  page: {
    padding: 40,
    fontFamily: "Helvetica",
    fontSize: 10,
    backgroundColor: "#FFFFFF",
    lineHeight: 1.5,
  },
  header: {
    flexDirection: "row",
    justifyContent: "space-between",
    alignItems: "center",
    marginBottom: 20,
    paddingBottom: 15,
    borderBottomWidth: 2,
    borderBottomColor: borderColor,
  },
  titleBox: {
    backgroundColor: borderColor,
    paddingVertical: 8,
    paddingHorizontal: 15,
    borderRadius: 4,
  },
  titleText: {
    color: "#FFFFFF",
    fontSize: 14,
    fontWeight: "bold",
    letterSpacing: 1,
  },
  dateText: {
    fontSize: 9,
    color: mutedTextColor,
  },
  section: {
    marginBottom: 15,
    borderWidth: 1,
    borderColor: "#E2E8F0",
    borderRadius: 4,
    overflow: "hidden",
  },
  sectionHeader: {
    backgroundColor: sectionBgColor,
    paddingVertical: 8,
    paddingHorizontal: 12,
    borderBottomWidth: 1,
    borderBottomColor: "#E2E8F0",
  },
  sectionTitle: {
    fontSize: 11,
    fontWeight: "bold",
    color: borderColor,
    textTransform: "uppercase",
    letterSpacing: 0.5,
  },
  sectionContent: {
    padding: 12,
  },
  row: {
    flexDirection: "row",
    marginBottom: 6,
  },
  label: {
    width: 120,
    fontWeight: "bold",
    color: mutedTextColor,
    fontSize: 9,
    textTransform: "uppercase",
  },
  value: {
    flex: 1,
    color: textColor,
    fontSize: 10,
  },
  textBlock: {
    color: textColor,
    fontSize: 10,
    lineHeight: 1.6,
    textAlign: "justify",
  },
  emptyText: {
    color: mutedTextColor,
    fontSize: 10,
    fontStyle: "italic",
  },
  footer: {
    position: "absolute",
    bottom: 30,
    left: 40,
    right: 40,
    textAlign: "center",
    fontSize: 8,
    color: mutedTextColor,
    borderTopWidth: 1,
    borderTopColor: "#E2E8F0",
    paddingTop: 10,
  },
  watermark: {
    position: "absolute",
    top: "50%",
    left: "50%",
    transform: "translate(-50%, -50%) rotate(-45)",
    fontSize: 60,
    color: "#F1F5F9",
    opacity: 0.5,
    fontWeight: "bold",
  },
});

export default function HistorialClinicoPDF({ data }) {
  if (!data || !data.paciente) {
    return (
      <Document>
        <Page size="A4" style={styles.page}>
          <Text style={styles.emptyText}>No hay datos disponibles</Text>
        </Page>
      </Document>
    );
  }

  const p = data.paciente;
  const currentDate = new Date().toLocaleDateString("es-CO", {
    year: "numeric",
    month: "long",
    day: "numeric",
  });

  const renderField = (field) => {
    if (!field) return "";
    if (typeof field === 'object') return field.nombre || field.nombreEPS || JSON.stringify(field);
    return field;
  };

  return (
    <Document>
      <Page size="A4" style={styles.page}>
        {/* Header */}
        <View style={styles.header}>
          <View style={styles.titleBox}>
            <Text style={styles.titleText}>HISTORIAL CLÍNICO</Text>
          </View>
          <Text style={styles.dateText}>Fecha de generación: {currentDate}</Text>
        </View>

        {/* Patient Info Section */}
        <View style={styles.section}>
          <View style={styles.sectionHeader}>
            <Text style={styles.sectionTitle}>Datos del Paciente</Text>
          </View>
          <View style={styles.sectionContent}>
            <View style={styles.row}>
              <Text style={styles.label}>Nombre Completo</Text>
              <Text style={styles.value}>
                {p.primer_Nombre} {p.segundo_Nombre || ""} {p.primer_Apellido} {p.segundo_Apellido || ""}
              </Text>
            </View>
            <View style={styles.row}>
              <Text style={styles.label}>Documento</Text>
              <Text style={styles.value}>{renderField(p.tipoDocumento)} {p.numero_Documento}</Text>
            </View>
            <View style={styles.row}>
              <Text style={styles.label}>Género</Text>
              <Text style={styles.value}>{renderField(p.genero) || "No especificado"}</Text>
            </View>
            <View style={styles.row}>
              <Text style={styles.label}>Teléfono</Text>
              <Text style={styles.value}>{p.telefono || "No registrado"}</Text>
            </View>
            <View style={styles.row}>
              <Text style={styles.label}>Email</Text>
              <Text style={styles.value}>{p.correoElectronico || "No registrado"}</Text>
            </View>
            {p.fecha_Nacimiento && (
              <View style={styles.row}>
                <Text style={styles.label}>Fecha de Nacimiento</Text>
                <Text style={styles.value}>{p.fecha_Nacimiento}</Text>
              </View>
            )}
            {p.direccion && (
              <View style={styles.row}>
                <Text style={styles.label}>Dirección</Text>
                <Text style={styles.value}>{p.direccion}</Text>
              </View>
            )}
          </View>
        </View>

        {/* Clinical History Section - Historia Base */}
        <View style={styles.section}>
          <View style={styles.sectionHeader}>
            <Text style={styles.sectionTitle}>Historia Base</Text>
          </View>
          <View style={styles.sectionContent}>
            {data.historiaBase ? (
              <Text style={styles.textBlock}>{data.historiaBase}</Text>
            ) : (
              <Text style={styles.emptyText}>No se ha registrado historia base.</Text>
            )}
          </View>
        </View>

        {/* Current Diagnosis */}
        <View style={styles.section}>
          <View style={styles.sectionHeader}>
            <Text style={styles.sectionTitle}>Diagnóstico Actual</Text>
          </View>
          <View style={styles.sectionContent}>
            {data.diagnosticoActual ? (
              <Text style={styles.textBlock}>{data.diagnosticoActual}</Text>
            ) : (
              <Text style={styles.emptyText}>No hay diagnóstico activo registrado.</Text>
            )}
          </View>
        </View>

        {/* Medical History / Antecedentes */}
        {data.antecedentes && data.antecedentes.length > 0 && (
          <View style={styles.section}>
            <View style={styles.sectionHeader}>
              <Text style={styles.sectionTitle}>Antecedentes Médicos</Text>
            </View>
            <View style={styles.sectionContent}>
              {data.antecedentes.map((ant, index) => (
                <View key={index} style={styles.row}>
                  <Text style={styles.value}>• {ant}</Text>
                </View>
              ))}
            </View>
          </View>
        )}

        {/* Allergies / Alergias */}
        {data.alergias && data.alergias.length > 0 && (
          <View style={styles.section}>
            <View style={styles.sectionHeader}>
              <Text style={styles.sectionTitle}>Alergias</Text>
            </View>
            <View style={styles.sectionContent}>
              <Text style={styles.textBlock}>{data.alergias.join(", ")}</Text>
            </View>
          </View>
        )}

        {/* Footer */}
        <Text style={styles.footer}>
          Documento generado por FisioTrack - Sistema de Gestión de Fisioterapia
        </Text>
      </Page>
    </Document>
  );
}
