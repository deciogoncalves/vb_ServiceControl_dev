Imports System
Imports System.ServiceProcess ' Add references "System.ServiceProcess"
Imports System.Diagnostics 'Para Debug.Print

Module ServiceMonitor

    '***********************************************************************************
    Public Function IniciarServico(ByVal ServiceName As String) As Integer

        Dim myServiceName As String = ServiceName '"MSSQL$SQLEXPRESS" 'service name of SQL Server Express
        Dim status As String  'service status (For example, Running or Stopped)
        Dim mySC As ServiceController

        Debug.Print("Service: " & myServiceName)

        If so.LogNivel >= 2 Then Call GeraLog("[Info] IniciarServico() -> Service: " & myServiceName)

        'display service status: For example, Running, Stopped, or Paused
        mySC = New ServiceController(myServiceName)
        Try
            status = mySC.Status.ToString
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) IniciarServico() -> Service not found. It is probably not installed." & ex.ToString)
            'Console.ReadLine()
            Return ic.erro.Exception
        End Try

        Debug.Print("Service status : " & status)
        If so.LogNivel >= 2 Then Call GeraLog("[Info] IniciarServico() -> Service status : " & status)

        'if service is Stopped or StopPending, you can run it with the following code.
        If mySC.Status.Equals(ServiceControllerStatus.Stopped) Or mySC.Status.Equals(ServiceControllerStatus.StopPending) Then
            Try
                If so.LogNivel >= 2 Then GeraLog("[Info] -> Starting the service...")
                mySC.Start()
                mySC.WaitForStatus(ServiceControllerStatus.Running)

                Debug.Print("The service is now " & mySC.Status.ToString)
                Call GeraLog("[Info] IniciarServico() -> The service [" + ServiceName + "] is now " + mySC.Status.ToString)
                Return CodigoRetorno.Sucesso

            Catch ex As Exception
                Debug.Print("Error in starting the service: " & ex.ToString)
                Call GeraLog("[Erro] (exception) IniciarServico() -> Error in starting the service [" + ServiceName + "]" + ex.ToString)
                Return CodigoRetorno.ServicoSQLParado
            End Try
        End If

        If UCase(status) = "RUNNING" Then
            Return ic.erro.SUCCESS
        Else
            Call GeraLog("[Erro] IniciarServico() -> Parâmetro inválido: [" + ServiceName + "]")
            Return ic.erro.InvalidParameter
        End If


    End Function

    '------------------------------------------------------------------------
    Private Function GetServiceSQLStatus(ByVal serviceSts As String) As Integer

        Dim listaSvcs() As ServiceProcess.ServiceController
        Dim SingleSvc As ServiceProcess.ServiceController
        Dim stsProcess As String = vbEmpty

        listaSvcs = ServiceProcess.ServiceController.GetServices

        Try
            For Each SingleSvc In listaSvcs

                If SingleSvc.ServiceName = serviceSts Then

                    If SingleSvc.Status.ToString = "Stopped" Then
                        Return ic.erro.ServiceDatabaseStopped    ' 'Serviço parado
                    ElseIf SingleSvc.Status.ToString = "Running" Then
                        Return ic.erro.SUCCESS  ' 'Sucesso
                    Else
                        'Return ic.erro.InvalidParameter ' Não encontrou parâmetro do comando
                    End If
                End If

            Next
        Catch e As Exception
            Call GeraLog("[Erro] (exception) GetServicesqlStatusEx() -> " + e.Message)
            Return ic.erro.Exception
        End Try

        Return ic.erro.InvalidParameter   ' Não encontrou nada

    End Function
End Module
