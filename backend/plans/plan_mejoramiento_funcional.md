# Plan de Mejoramiento Funcional - FisioTrackWeb

Este documento presenta las mejoras propuestas para el sistema FisioTrackWeb, organizando cada concepto con una explicación técnica y una analogía en lenguaje sencillo para facilitar la comprensión de cualquier persona involucrada en el proyecto.

---

## 1. Plan de tratamiento: inicio/fin proyectado vs. citas reales

El plan de tratamiento es la "hoja de ruta" que el fisioterapeuta diseña para el paciente: objetivos, número de sesiones, frecuencia y un rango de fechas ideal. En la vida real, esas fechas se van ajustando según la disponibilidad, inasistencias o cambios clínicos, por eso el sistema debe separar el **plan teórico** (proyectado) del **plan ejecutado** (citas reales).

- `Plan de tratamiento (teórico)` guarda la fecha de inicio y fin *proyectadas*, el número total de sesiones, la frecuencia (Lunes, Miércoles, Viernes) y el profesional responsable.
- `Sesiones` registra cada cita con fecha y hora reales, el profesional, la sala y los recursos usados.
- El sistema compara cuántas sesiones del plan ya se han realizado, cuántas faltan y puede forzar una reevaluación después de cierto número de sesiones (por ejemplo, cada 10).

**En lenguaje de software para cualquiera:**

Imagina que el plan de tratamiento es como un "capítulo" de un libro de recuperación, donde dices cuántas páginas quieres leer (sesiones) y en qué días, pero en la vida real lees más rápido o más lento. El sistema solo guarda esa "idea inicial" del capítulo, y luego registra página por página conforme el paciente viene a la clínica. Así puedes saber siempre cuánto te falta de ese capítulo y cuándo debes revisar si el libro cambia de rumbo.

---

## 2. Gestión de recursos: profesional, sala y equipo

En fisioterapia, agendar una cita no es solo reservar al profesional; también hay que asegurar la **sala** y el **equipo** (ultrasonido, electroterapia, bicicleta, etc.). El sistema debe tratar cada cita como una combinación de tres recursos:

- Profesional (fisioterapeuta).
- Sala (box, gimnasio, hidroterapia, sala de procedimientos).
- Equipo biomédico o recursos terapéuticos utilizados.

El calendario solo debe permitir crear una cita si los tres recursos están libres en el mismo horario, y debe respetar la capacidad de cada sala (por ejemplo, máximo 6 pacientes en el gimnasio al mismo tiempo).

**En lenguaje de software para cualquiera:**

Es como agendar una sala de juegos en un gimnasio: necesitas al entrenador, el área de máquinas y que haya suficiente espacio para todos. Si el entrenador está libre pero todas las máquinas están ocupadas, no puedes agendar. El sistema mira los tres al mismo tiempo antes de dejarte bloquear la cita.

---

## 3. Múltiples fisioterapeutas en un mismo plan de tratamiento

En la práctica clínica, hay dos modelos:

1. **Fisioterapeuta de referencia**: un solo profesional se encarga de todo el plan.
2. **Equipo especializado**: varios fisioterapeutas, cada uno con su especialidad (ortopedia, neuro, respiratoria, suelo pélvico), trabajan en el mismo plan de tratamiento, con el mismo paciente y el mismo objetivo general.

Para que el sistema lo sepa y lo permita, se usan reglas de negocio:

- El plan tiene un campo `id_fisioterapeuta_responsable` (el que lo abre).
- Además, puede tener un campo `id_equipo` (por ejemplo, "Neurorrehab" o "Suelo pélvico").
- También puede tener un flag `flag_es_multidisciplinario = true/false` que indica si otros profesionales pueden participar.

Cuando el responsable marca que el plan es multidisciplinario o el caso entra en una categoría de alta complejidad (por ejemplo, ACV, lesión medular, cáncer), el sistema permite que otros fisioterapeutas del mismo equipo puedan registrar sesiones en ese mismo plan, siempre firmando por ellos mismos.

**En lenguaje de software para cualquiera:**

Piensa que el plan de tratamiento es un proyecto de equipo, donde hay un "jefe" (fisioterapeuta responsable) y un "equipo de trabajo" (por ejemplo, un equipo de neurorehabilitación). El sistema guarda el nombre del jefe y el nombre del equipo. Si el plan está marcado como "para equipo", cualquiera de los miembros de ese equipo puede trabajar en el mismo proyecto, pero cada uno firma lo que hizo. El sistema solo deja que otros intervengan si el plan tiene el equipo definido y el permiso de "multidisciplinario" activado.

---

## 4. Cómo se forman los equipos de fisioterapeutas y qué significa `id_equipo`

En el mundo real, los fisioterapeutas no se organizan de forma aleatoria; se agrupan en equipos según la especialidad o el tipo de pacientes que atienden (ortopedia, neuro-rehabilitación, pediatría, suelo pélvico, cardiopulmonar, etc.). El sistema refleja esto modelando un concepto de **equipo clínico**:

- Existe una tabla `Equipos` (o `ClinicalTeams`):
  - `id_equipo`
  - Nombre del equipo (ej. "Neurorrehab", "Ortopedia", "Suelo pélvico")
  - Descripción del tipo de pacientes o patologías que maneja.
- Cada fisioterapeuta se asocia a uno o más equipos en su perfil.
- Cada plan de tratamiento puede tener un `id_equipo` que dice a qué grupo de profesionales pertenece.

Cuando el profesional responsable abre un plan que sabe que va a ser atendido por varios terapeutas, puede:

- Seleccionar el equipo al que pertenece.
- Marcar el plan como "multidisciplinario".

A partir de entonces, el sistema permite que otros fisioterapeutas de ese equipo puedan registrar sesiones en el mismo plan, siempre respetando la regla de firma individual.

**En lenguaje de software para cualquiera:**

Es como que en una empresa hay equipos de trabajo: "equipo de marketing", "equipo de tecnología", "equipo de diseño".

En el sistema, los fisioterapeutas se "inscriben" en uno o más equipos según su especialidad, y cada plan de tratamiento puede decir: "este plan pertenece al equipo de neurorehabilitación".

Si el plan dice que pertenece a ese equipo, cualquier fisioterapeuta de neurorehabilitación puede trabajar en el mismo plan, pero el sistema recuerda cuál es el líder del plan y quién hizo cada sesión, como si cada uno firmara un papel.

---

## 5. Alineamiento con la normativa: RIPS, CUPS, CIE-10 y interoperabilidad

El sistema debe cumplir con la Ley 528, la Resolución 3100/2019 y la Resolución 866/2021, que exigen:

- Historia clínica estructurada, interoperable y con datos mínimos definidos.
- Registro exacto de procedimientos (CUPS), diagnóstico (CIE-10) y fecha de la atención para evitar glosas.
- Consentimiento explícito del paciente y control de acceso a los datos.

En el software, esto se traduce en:

- Forzar que cada sesión tenga un CUPS, CIE-10 y fecha/hora reales consistentes.
- Diseñar la historia clínica según los grupos de datos definidos por norma.
- Tener un módulo de RIPS y facturación que se vincule a la sesión real, no solo al plan proyectado.

**En lenguaje de software para cualquiera:**

El sistema se comporta como un "libro de contabilidad médica": anota lo que el paciente necesita (CUPS), el motivo (CIE-10), y exactamente cuándo se hizo. Si algo no coincide, el sistema pone en rojo antes de enviar la factura, para que no lo rechace la EPS. Además, guarda todo de forma ordenada por ley, para que otros sistemas de salud puedan entenderlo si el paciente lo autoriza.

---

## 6. Validación de especialidades, firmas, audit trail y consentimiento

El sistema debe asegurar que:

- Solo los profesionales con la especialidad adecuada puedan registrar ciertos procedimientos.
- Cada nota de sesión esté firmada por el profesional que la realizó, sin firmas delegadas.
- Toda interacción con la historia clínica quede registrada (quién entró, qué modificó, cuándo).
- El consentimiento del paciente esté registrado (para tratamiento, RIPS, interoperabilidad, telemedicina, etc.).

Esto se logra con:

- Perfiles de profesionales que indican su especialidad.
- Reglas de negocio que bloquean ciertos CUPS si el profesional no tiene la especialidad.
- `Audit trail` (registro de auditoría) de toda apertura/edición/impresión de la historia clínica.
- Un módulo de consentimientos donde se guardan los tipos de permiso que el paciente ha dado.

**En lenguaje de software para cualquiera:**

El sistema es como un "guarda de seguridad clínica": revisa la tarjeta de identificación y la especialidad del fisioterapeuta antes de dejarlo anotar ciertos procedimientos. Cada vez que alguien abre la historia del paciente, firma un registro invisible que dice quién fue, y si el paciente no autorizó que se compartan datos, el sistema no los envía. Así respetas la ética, la ley y la privacidad.

---

## 7. Resumen práctico: cómo el sistema sabe cuándo puede haber varios fisioterapeutas en un plan

El sistema "sabe" que se permite intervención de múltiples fisioterapeutas si:

- El plan tiene `id_equipo` definido y `flag_es_multidisciplinario = true`.
- El caso entra en una categoría de alta complejidad (por ejemplo, ACV, lesión medular, oncológico, salud mental, cardiopulmónar, etc.), y el sistema o el responsable lo marcan como tal.
- El profesional que intenta crear una sesión pertenece al equipo asociado al plan.

En cualquier otro caso (por ejemplo, lumbalgia simple en una clínica de barrio), el sistema asume que solo el responsable del plan puede registrar sesiones, y bloquea intervenciones de otros profesionales a menos que el responsable habilite explícitamente el modo "equipo".

**En lenguaje de software para cualquiera:**

El sistema funciona como un club de especialistas: cada fisioterapeuta pertenece a uno o varios equipos (clubes), y cada plan de tratamiento puede decir: "este plan solo es manejado por el equipo de neurorehabilitación".

Si el plan dice que pertenece a ese equipo y está marcado como "multidisciplinario", cualquiera de los miembros de ese equipo puede trabajar en el plan y registrar sus sesiones, pero el sistema siempre recuerda quién es el dueño del plan, quién hizo cada sesión y cuándo debe cerrar el capítulo para reevaluar.

Así, FisioTrackWeb no solo es una agenda, sino un sistema clínico que entiende la realidad de la fisioterapia moderna: un plan claro, fechas flexibles, equipos de trabajo bien definidos y trazabilidad total de cada paso del paciente.
