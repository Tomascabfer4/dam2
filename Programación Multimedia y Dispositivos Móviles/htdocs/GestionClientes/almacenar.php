<?php
// Permitir solicitudes desde cualquier origen
header("Access-Control-Allow-Origin: *");
header("Access-Control-Allow-Headers: Content-Type");
header("Access-Control-Allow-Methods: POST");
header("Content-Type: application/json");

// Obtener datos enviados desde Angular
$postData = json_decode(file_get_contents("php://input"), true);

if ($postData) {
    $nombre = $postData['nombre'];
    $apellidos = $postData['apellidos'];
    $telefono = $postData['telefono'];
    $email = $postData['email'];

    // Conectar a la base de datos
    $conn = new mysqli("localhost", "root", "root", "gestionclientes");

    if ($conn->connect_error) {
        die("Error de conexión: " . $conn->connect_error);
    }

    // Insertar datos
    $sql = "INSERT INTO clientes (nombre, apellidos, telefono, email) VALUES ('$nombre', '$apellidos', '$telefono','$email')";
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

