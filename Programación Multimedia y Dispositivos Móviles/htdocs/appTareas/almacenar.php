<?php
// Permitir solicitudes desde cualquier origen
header("Access-Control-Allow-Origin: *");
header("Access-Control-Allow-Headers: Content-Type");
header("Access-Control-Allow-Methods: POST");
header("Content-Type: application/json");

// Obtener datos enviados desde Angular
$postData = json_decode(file_get_contents("php://input"), true);

if ($postData) {
    $titulo = $postData['titulo'];
    $descripcion = $postData['descripcion'];
    $hide = $postData['hide'];
    $modificar = $postData['modificar'];
    $prioridad = $postData['prioridad'];

    // Conectar a la base de datos
    $conn = new mysqli("localhost", "root", "root", "apptareas");

    if ($conn->connect_error) {
        die("Error de conexión: " . $conn->connect_error);
    }

    // Insertar datos
    $sql = "INSERT INTO tareas (titulo, descripcion, hide, modificar, prioridad)
            VALUES ('$titulo', '$descripcion', '$hide', '$modificar', '$prioridad')";
    if ($conn->query($sql) === TRUE) {
        echo json_encode(["message" => "Datos guardados correctamente."]);
    } else {
        echo json_encode(["message" => "Error al guardar los datos: " . $conn->error]);
    }

    $conn->close();
} else {
    echo json_encode(["message" => "No se recibieron datos."]);
}
?>

