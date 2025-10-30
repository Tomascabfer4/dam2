<?php
header("Access-Control-Allow-Origin: *");
header("Access-Control-Allow-Headers: Content-Type");
header("Access-Control-Allow-Methods: GET");
header("Content-Type: application/json");

// Conexión a la base de datos
$conn = new mysqli("localhost", "root", "root", "apptareas");

// Verifica la conexión
if ($conn->connect_error) {
    echo json_encode(["error" => "Error de conexión: " . $conn->connect_error]);
    exit;
}

// Consulta para leer los datos
$sql = "SELECT titulo, descripcion, hide, modificar, prioridad FROM tareas";
$result = $conn->query($sql);

$data = [];
if ($result->num_rows > 0) {
    // Convierte cada fila de la consulta en un array asociativo
    while ($row = $result->fetch_assoc()) {
        $data[] = $row;
    }
    // Respuesta JSON
    echo json_encode($data);
} else {
    echo json_encode(["message" => "No se encontraron datos"]);
}

$conn->close();
?>