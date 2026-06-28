<Page x:Class="CanteenApp.Pages.CheckoutPage"
      xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
      xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
      Background="{StaticResource LightBgBrush}"
      Title="Оформление заказа">

    <Grid Margin="24">
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
            <RowDefinition Height="Auto"/>
        </Grid.RowDefinitions>

        <TextBlock Grid.Row="0" Text="Оформление заказа"
                   FontSize="20" FontWeight="Bold"
                   Foreground="{StaticResource TextBrush}" Margin="0,0,0,20"/>

        <StackPanel Grid.Row="1">

            <!-- ─── Выбор места ──────────────────────────────────────────── -->
            <TextBlock Text="Свободное место:" FontSize="15"
                       Foreground="{StaticResource SubTextBrush}" Margin="0,0,0,6"/>
            <ComboBox x:Name="CmbSeat" Height="38" Margin="0,0,0,20"
                      DisplayMemberPath="SeatNumber"
                      SelectedValuePath="Id"/>

            <!-- ─── Способ оплаты ────────────────────────────────────────── -->
            <TextBlock Text="Способ оплаты:" FontSize="15"
                       Foreground="{StaticResource SubTextBrush}" Margin="0,0,0,6"/>
            <ComboBox x:Name="CmbPayment" Height="38" Margin="0,0,0,20"
                      DisplayMemberPath="MethodName"
                      SelectedValuePath="Id"
                      SelectionChanged="CmbPayment_SelectionChanged"/>

            <!-- ─── Поле суммы наличных (видно только при "Наличные") ──── -->
            <StackPanel x:Name="CashPanel" Visibility="Collapsed">
                <TextBlock Text="Сумма наличных (₽):" FontSize="15"
                           Foreground="{StaticResource SubTextBrush}" Margin="0,0,0,6"/>
                <TextBox x:Name="TxtCash" Height="38" FontSize="15"
                         Padding="8,4" Margin="0,0,0,8"/>
                <TextBlock x:Name="TxtChange" FontSize="15"
                           Foreground="{StaticResource PrimaryBrush}"
                           Margin="0,0,0,20"/>
            </StackPanel>

            <!-- ─── Итог ─────────────────────────────────────────────────── -->
            <Border Background="White" CornerRadius="8" Padding="16"
                    BorderBrush="{StaticResource AccentBrush}" BorderThickness="2"
                    Margin="0,0,0,0">
                <StackPanel>
                    <TextBlock Text="К оплате:" FontSize="14"
                               Foreground="{StaticResource SubTextBrush}"/>
                    <TextBlock x:Name="TxtTotal" FontSize="24" FontWeight="Bold"
                               Foreground="{StaticResource PrimaryBrush}"/>
                </StackPanel>
            </Border>

        </StackPanel>

        <!-- ─── Кнопка подтверждения ────────────────────────────────────── -->
        <Button Grid.Row="2" Content="✅  Подтвердить заказ"
                Style="{StaticResource GreenButton}"
                FontSize="16" Margin="0,16,0,0"
                HorizontalAlignment="Center"
                Click="BtnConfirm_Click"/>
    </Grid>
</Page>
