$timeout = 600
$elapsed = 0

Write-Host "Waiting for Rollout..."

while ($elapsed -lt $timeout)
{
    $status = kubectl get rollout gateway -n nautilus -o jsonpath="{.status.phase}"

    Write-Host "Current Status : $status"

    if ($status -eq "Healthy")
    {
        Write-Host "Rollout Healthy"
        exit 0
    }

    if ($status -eq "Degraded")
    {
        Write-Host "Rollout Failed"
        exit 1
    }

    Start-Sleep 10

    $elapsed += 10
}

throw "Timeout waiting for rollout."